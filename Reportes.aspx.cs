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
using OfficeOpenXml;
using System.IO;
using File = System.IO.File;



//using System.Security.Claims;
//using System.Web.Security;

public partial class Reportes : System.Web.UI.Page
{

    public static void log(string texto)
    {
        string pathLog = @"Z:\APPS\PROD\webroot\Avanterlatam\medicos\log";
        StreamWriter sw = new StreamWriter(pathLog + @"\" + "log" +
                 System.DateTime.Now.Month.ToString() + ".txt", true);
        sw.WriteLine(System.DateTime.Now + ": " + texto);
        sw.Close();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        //CrearExcelDeMedicos(getHojaMedicos("5050"), "Z:\\APPS\\PROD\\webroot\\BonosdermoAdmin\\2.0\\medicos\\rpt\\reporte_medicos.xlsx");
        //CrearExcelDeMedicos(getHojaMedicos("5050"), "Z:\\APPS\\PROD\\webroot\\Avanterlatam\\medicos\\rpt\\medicos.xlsx");

    }
	
    [WebMethod]
    public static string PrimerHoja(string codLab)
    {
		try
		{
			log("entramos");
			string filePath = "Z:\\APPS\\PROD\\webroot\\Avanterlatam\\medicos\\rpt\\";
			filePath += "medicos_"+ codLab + ".xlsx";
			if(codLab != "5010"){
				CrearExcelDeMedicos(getHojaMedicos(codLab), filePath);
			}
			
			return filePath;

		}
		catch (Exception ex)
		{

			log("Error en DownloadFile: " + ex.Message);
			throw new HttpException(500, "Internal Server Error: " + ex.Message);
		}
	}


        /*public static string DownloadFile(string filePath)
        {
            try
            {

                if (File.Exists(filePath))
                {
                    byte[] fileBytes = File.ReadAllBytes(filePath);
                    return Convert.ToBase64String(fileBytes);
                }
                else
                {
                    throw new FileNotFoundException("File not found: " + filePath);
                }
            }
            catch (Exception ex)
            {

                Utiles.log("Error en DownloadFile: " + ex.Message);
                throw new HttpException(500, "Internal Server Error: " + ex.Message);
            }
        }*/



    public static void msjeError(string titulo, string mensaje, int tipo = 1)
    {
        //Type cstype = this.GetType();

        StringBuilder sb = new StringBuilder();
        if (tipo == 1)
        {
            sb.Append("<script>  $(function () { swal({title: '" + titulo + "',text: '" + mensaje + "',type: 'error',confirmButtonText: 'Continuar'});});</script>");
        }
        else
            sb.Append("<script>  $(function () { swal({title: '" + titulo + "',text: '" + mensaje + "',type: 'success',confirmButtonText: 'Continuar'});});</script>");

    }

        public static IList<HojaMedicos> getHojaMedicos(string codLab)
        {
            HojaMedicos item = new HojaMedicos();
            SqlConnection dc;
            try
            {
                dc = new SqlConnection(ConfigurationManager.ConnectionStrings["dermoConn"].ConnectionString);
                IDataReader lector;
                SqlCommand command = new SqlCommand();
                command.CommandType = CommandType.StoredProcedure;
                using (dc)
                {
                    dc.Open();

                    command.Connection = dc;

                    var parametros = new SqlParameter[]
                                 {
                                  new SqlParameter
                                     {
                                         SqlDbType = SqlDbType.VarChar,
                                         Direction = ParameterDirection.Input,
                                         ParameterName = "@codLab",
                                         Value = codLab
                                     }
                                 };
                    command.Parameters.AddRange(parametros);

                    command.CommandText = "Hoja1RptDermo";
                    lector = command.ExecuteReader();

                    IList<HojaMedicos> lista;
                    lista = new List<HojaMedicos>();

                    while (lector.Read())
                    {

                        item = new HojaMedicos();
                        item.CastDR(lector);
                        lista.Add(item);
                    }
                    lector.Close();
                    lector.Dispose();

                    dc.Close(); dc.Dispose();
                    return lista;
                }
            }
            catch (Exception ex)
            {
                dc = new System.Data.SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings["dermoConn"].ConnectionString);
                dc.Close(); dc.Dispose();
                throw new Exception(ex.Message);
            }
        }



        public static void CrearExcelDeMedicos(IList<HojaMedicos> listaMedicos, string path)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial; 
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Medicos");

                // Añade los encabezados
                worksheet.Cells["A1"].Value = "codigoEnLab";
                worksheet.Cells["B1"].Value = "apellido";
                worksheet.Cells["C1"].Value = "nombre";
                worksheet.Cells["D1"].Value = "numMatriculaN";
                worksheet.Cells["E1"].Value = "numMatriculaP";
                worksheet.Cells["F1"].Value = "Especialidad";
                worksheet.Cells["G1"].Value = "email";
                worksheet.Cells["H1"].Value = "fecAltaBonos";
                worksheet.Cells["I1"].Value = "codDeInv";
                worksheet.Cells["J1"].Value = "APM";
                // Continúa con otros campos según necesites...
                
                // Añade los datos
                int row = 2;
                foreach (var medico in listaMedicos)
                {
                    worksheet.Cells[row, 1].Value = medico.codigoEnLab;
                    worksheet.Cells[row, 2].Value = medico.apellido;
                    worksheet.Cells[row, 3].Value = medico.nombre;
                    worksheet.Cells[row, 4].Value = medico.numMatriculaN;
                    worksheet.Cells[row, 5].Value = medico.numMatriculaP;
                    worksheet.Cells[row, 6].Value = medico.Especialidad;
                    worksheet.Cells[row, 7].Value = medico.email;
                    /*if (string.IsNullOrEmpty(medico.fecAltaBonos))
                    {
                        worksheet.Cells[row, 8].Value = null; // Asegura que las celdas vacías permanezcan vacías
                    }
                    else
                    {
                        DateTime fecha;
                        if (DateTime.TryParse(medico.fecAltaBonos, out fecha))
                        {
                            worksheet.Cells[row, 8].Value = fecha; // Asegura que solo se asignan fechas válidas
                        }
                        else
                        {
                            worksheet.Cells[row, 8].Value = null; // Manejo de error si la fecha no es válida
                        }
                    }*/
            if (string.IsNullOrEmpty(medico.fecAltaBonos))
            {
                worksheet.Cells[row, 8].Value = null; // Asegura que las celdas vacías permanezcan vacías
            }
            else
            {
                DateTime fecha;
                if (DateTime.TryParse(medico.fecAltaBonos, out fecha))
                {
                    worksheet.Cells[row, 8].Style.Numberformat.Format = "yyyy-mm-dd"; // Formato de fecha en Excel
                    worksheet.Cells[row, 8].Value = fecha; // Asegura que solo se asignan fechas válidas
                }
                else
                {
                    worksheet.Cells[row, 8].Value = medico.fecAltaBonos; // Manejo de error si la fecha no es válida
                }
            }
                
                    worksheet.Cells[row, 9].Value = medico.codDeInv;
                    worksheet.Cells[row, 10].Value = medico.APM;
                    row++;
                }

                // Ajusta el tamaño de las columnas
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                // Guarda el archivo
                FileInfo fileInfo = new FileInfo(path);
                package.SaveAs(fileInfo);
            }
        }



}

