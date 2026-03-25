using System;
using System.Collections.Generic;
using System.Linq;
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
using Newtonsoft.Json;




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
           IList<Medico> medicos = srv.getMedicosCongresos(codLab,codMed,apellidoMed,nombreMed,idMedico);
		   
		  var medicosOrdenados = medicos.OrderBy(m => m.apellido).ThenBy(m => m.nombre).ToList();


            return new ApiResponse<IList<Medico>>
			{
				Success = true,
				Data = medicosOrdenados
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
}

