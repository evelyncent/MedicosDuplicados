using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.IO;

/// <summary>
/// Consumir SP de DERMO
/// </summary>
public class Insert
{
    public static void log(string texto)
    {

        string pathLog = @"Z:\APPS\PROD\webroot\BonosdermoAdmin\4.0\log";
        StreamWriter sw = new StreamWriter(pathLog + @"\" + "log" +
                 System.DateTime.Now.Month.ToString() + ".txt", true);
        sw.WriteLine(System.DateTime.Now + ": " + texto);
        sw.Close();
    }
	public static void I_LogBackDermo(LogBackDermo instancia)
	{
		SqlConnection dc = new SqlConnection();
		dc = new System.Data.SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings["LogConn"].ConnectionString);
		SqlCommand command = new SqlCommand();
		command.Connection = dc;
		command.CommandType = CommandType.StoredProcedure;
		using (dc)
		{
			try
			{
				dc.Open();
				var parametros = new SqlParameter[]
				{
			new SqlParameter
			{
				SqlDbType = SqlDbType.DateTime,
				Direction = ParameterDirection.Input,
					ParameterName ="@fecha",
				Value = instancia.fecha
			},
			new SqlParameter
			{
				SqlDbType = SqlDbType.VarChar,
				Direction = ParameterDirection.Input,
					ParameterName ="@descripcion",
				Value = instancia.descripcion
			},
			new SqlParameter
			{
				SqlDbType = SqlDbType.VarChar,
				Direction = ParameterDirection.Input,
					ParameterName ="@usuario",
				Value = instancia.usuario
			},
			new SqlParameter
			{
				SqlDbType = SqlDbType.VarChar,
				Direction = ParameterDirection.Input,
					ParameterName ="@codLab",
				Value = instancia.codLab
			},
			new SqlParameter
			{
				SqlDbType = SqlDbType.VarChar,
				Direction = ParameterDirection.Input,
					ParameterName ="@tipo",
				Value = instancia.tipo.ToString()
			}
				};
				command.Parameters.AddRange(parametros);
				command.CommandText = "I_LogBACKDERMO";
				command.ExecuteNonQuery();
				dc.Close();
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}
	}


}