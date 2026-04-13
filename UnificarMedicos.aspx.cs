using System;
using System.Collections.Generic;

using System.Web;
using System.Web.Services;//ESTO
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using System.Data;
using System.IO;
using System.Text;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.HtmlControls;







//using System.Security.Claims;
//using System.Web.Security;

public partial class UnificarMedicos : System.Web.UI.Page
{


    protected void Page_Load(object sender, EventArgs e)
    {



    }


   [WebMethod]
    public static ApiResponse<IList<Medico>>  getMedicos(string codLab, 
            string codMed, string apellidoMed, string nombreMed, int idMedico)
    {

        try{
		    if (!EsCombinacionValida(codMed, apellidoMed, idMedico, nombreMed))
			{
				return new ApiResponse<IList<Medico>>
				{
					Success = false,
					ErrorMessage = "La combinación de parámetros es inválida."
				};
			}

            Select srv = new Select();
            IList<Medico> medicos = srv.getMedicosCongresos(codLab, codMed, apellidoMed, nombreMed, idMedico);

            // En lugar de ordenar acá, devolvemos la lista directa. 
            // (Si querés que aparezcan ordenados, después lo ajustamos en el SQL).
            

            return new ApiResponse<IList<Medico>>
			{
				Success = true,
				Data = medicos
            };

        }
        catch(Exception ex){
		   LogBackDermo log = new LogBackDermo(DateTime.Now, "UnificarMedicos - getMedicos: " + ex.Message,"usuario", codLab, LogBackDermo.TipoLog.ERROR);
		   Insert.I_LogBackDermo(log);
		   
		   return new ApiResponse<IList<Medico>>
			{
				Success = false,
				ErrorMessage = ex.Message
			};
        }
    }



    [WebMethod]
    public static ApiResponse<IList<Especialidad>> getEspecialidades(string codLab)
    {
        try{

           Select srv = new Select();
           var especialidades = srv.getEspecialidades(codLab);
		   
		   return new ApiResponse<IList<Especialidad>>
			{
				Success = true,
				Data = especialidades
			};
        }
        catch(Exception ex){
		   LogBackDermo log = new LogBackDermo(DateTime.Now, "UnificarMedicos - getEspecialidades: " + ex.Message,"usuario", codLab, LogBackDermo.TipoLog.ERROR);
		   Insert.I_LogBackDermo(log);
		   return new ApiResponse<IList<Especialidad>>
			{
				Success = false,
				ErrorMessage = ex.Message
			};
        }
    }
	
	private static bool EsCombinacionValida(string codMed, string apellidoMed, int idMedico, string nombreMed)
	{
		if (!string.IsNullOrEmpty(codMed))
		{
			if (string.IsNullOrEmpty(apellidoMed) && idMedico == 0)
			{
				return false;
			}
		}

		if (!string.IsNullOrEmpty(apellidoMed) && string.IsNullOrEmpty(codMed) && idMedico == 0)
		{
			return true;
		}

		return true;
	}

    [WebMethod]
    public static ApiResponse<bool> ProcesarUnificacion(int idPrincipal, int idDuplicado, string codLab)
    {
        try
        {
            Select srv = new Select();

            // 1. Buscamos ambos médicos para validar requisitos del Word
            Medico principal = srv.getMedicoPorId(idPrincipal, codLab);
            Medico duplicado = srv.getMedicoPorId(idDuplicado, codLab);

            if (principal == null || duplicado == null)
                return new ApiResponse<bool> { Success = false, ErrorMessage = "No se encontraron los médicos." };

            // 2. REQUISITO WORD: Validar nombres en DERMO (No se pueden unificar si son distintos)
            // Usamos ToUpper() y Trim() para que un espacio no nos bloquee
            if (principal.nombre.Trim().ToUpper() != duplicado.nombre.Trim().ToUpper() ||
                principal.apellido.Trim().ToUpper() != duplicado.apellido.Trim().ToUpper())
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    ErrorMessage = "RESTRICCIÓN: Los nombres en DERMO no coinciden. No se permite la unificación."
                };
            }

            // 3. REQUISITO WORD: Validar Códigos Internos (CodEnLabo)
            if (!string.IsNullOrEmpty(principal.codigoEnLab) && !string.IsNullOrEmpty(duplicado.codigoEnLab))
            {
                if (principal.codigoEnLab != duplicado.codigoEnLab)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        ErrorMessage = "RESTRICCIÓN: Los médicos tienen distintos códigos internos de laboratorio. Requiere autorización manual."
                    };
                }
            }

            // 4. PROCESO DE UNIFICACIÓN (Updates en cascada)
            // Usamos una transacción o una serie de updates para mover los registros
            // Según el Word: MedicoMensaje, MedicoApmEnvio, MedicoApmH, RecetaEnvio, MedicoApm, RecetaCabecera

            bool resultado = ProcesosDermo.UnificarRegistrosMedicos(idPrincipal, idDuplicado);

            if (resultado)
            {
                // Opcional: Loguear la acción exitosa
                LogBackDermo log = new LogBackDermo(DateTime.Now, "Unificación exitosa: ID " + idDuplicado + " movido a ID " + idPrincipal, "usuario", codLab, LogBackDermo.TipoLog.INFO);
                Insert.I_LogBackDermo(log);

                return new ApiResponse<bool> { Success = true, Data = true };
            }
            else
            {
                return new ApiResponse<bool> { Success = false, ErrorMessage = "Error al ejecutar los updates en la base de datos." };
            }
        }
        catch (Exception ex)
        {
            LogBackDermo log = new LogBackDermo(DateTime.Now, "Error en ProcesarUnificacion: " + ex.Message, "usuario", codLab, LogBackDermo.TipoLog.ERROR);
            Insert.I_LogBackDermo(log);
            return new ApiResponse<bool> { Success = false, ErrorMessage = ex.Message };
        }
    }
}

