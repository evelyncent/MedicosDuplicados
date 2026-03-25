using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;


/// <summary>
/// Consumir SP de DERMO
/// </summary>
public class Select
{
       public IList<Medico> getMedicosDermo(string codLab, string codMed, string apellidoMed, string nombreMed, string email)
        {
            Medico item = new Medico();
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
                                     },
                                  new SqlParameter
                                     {
                                         SqlDbType = SqlDbType.VarChar,
                                         Direction = ParameterDirection.Input,
                                         ParameterName = "@codMed",
                                         Value = codMed
                                     },
                                     new SqlParameter
                                     {
                                         SqlDbType = SqlDbType.VarChar,
                                         Direction = ParameterDirection.Input,
                                         ParameterName = "@apellido",
                                         Value = apellidoMed
                                     },
                                  new SqlParameter
                                     {
                                         SqlDbType = SqlDbType.VarChar,
                                         Direction = ParameterDirection.Input,
                                         ParameterName = "@nombre",
                                         Value = nombreMed
                                     }
,
                                  new SqlParameter
                                     {
                                         SqlDbType = SqlDbType.VarChar,
                                         Direction = ParameterDirection.Input,
                                         ParameterName = "@email",
                                         Value = email
                                     }
                                 };
                    command.Parameters.AddRange(parametros);

                    command.CommandText = "getMedicosPlataformas";
                    lector = command.ExecuteReader();

                    IList<Medico> lista;
                    lista = new List<Medico>();

                    while (lector.Read())
                    {

                        item = new Medico();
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

       public IList<Medico> getMedicosCongresos(string codLab, string codMed, string apellidoMed, string nombreMed, int idMedico)
        {
            Medico item = new Medico();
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
                                     },
                                  new SqlParameter
                                     {
                                         SqlDbType = SqlDbType.VarChar,
                                         Direction = ParameterDirection.Input,
                                         ParameterName = "@codMed",
                                         Value = codMed
                                     },
                                     new SqlParameter
                                     {
                                         SqlDbType = SqlDbType.VarChar,
                                         Direction = ParameterDirection.Input,
                                         ParameterName = "@apellido",
                                         Value = apellidoMed
                                     },
                                  new SqlParameter
                                     {
                                         SqlDbType = SqlDbType.VarChar,
                                         Direction = ParameterDirection.Input,
                                         ParameterName = "@nombre",
                                         Value = nombreMed
                                     }
,
                                  new SqlParameter
                                     {
                                         SqlDbType = SqlDbType.Int,
                                         Direction = ParameterDirection.Input,
                                         ParameterName = "@idMedico",
                                         Value = idMedico
                                     }
                                 };
                    command.Parameters.AddRange(parametros);

                    command.CommandText = "getMedicosCongresos";
                    lector = command.ExecuteReader();

                    IList<Medico> lista;
                    lista = new List<Medico>();

                    while (lector.Read())
                    {

                        item = new Medico();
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




       public string resetearMedicoLabo(string codLab, int idMedico)
        {
            string resultado = "";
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
                                     },
                                  new SqlParameter
                                     {
                                         SqlDbType = SqlDbType.Int,
                                         Direction = ParameterDirection.Input,
                                         ParameterName = "@idMedico",
                                         Value = idMedico
                                     }
                                 };
                    command.Parameters.AddRange(parametros);

                    command.CommandText = "resetMedicoEnLabo";
                    lector = command.ExecuteReader();

                    while (lector.Read())
                    {
                        resultado = lector[0].ToString();
                    }
                    lector.Close();
                    lector.Dispose();

                    dc.Close(); dc.Dispose();
                    return resultado;
                }
            }
            catch (Exception ex)
            {
                dc = new System.Data.SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings["dermoConn"].ConnectionString);
                dc.Close(); dc.Dispose();
                throw new Exception(ex.Message);
            }
        }

       public IList<Especialidad> getEspecialidades(string codLab)
        {
			Especialidad item = new Especialidad();
            SqlConnection dc;
            try
            {
				if(codLab != "5110"){
					dc = new SqlConnection(ConfigurationManager.ConnectionStrings["dermoConn"].ConnectionString);
				}
				else{
					dc = new SqlConnection(ConfigurationManager.ConnectionStrings["euroConn"].ConnectionString);
				}
					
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

                    command.CommandText = "selectEspecialidades";
                    lector = command.ExecuteReader();

                    IList<Especialidad> lista;
                    lista = new List<Especialidad>();

                    while (lector.Read())
                    {
                        item = new Especialidad();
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
                if(codLab != "5110"){
					dc = new SqlConnection(ConfigurationManager.ConnectionStrings["dermoConn"].ConnectionString);
				}
				else{
					dc = new SqlConnection(ConfigurationManager.ConnectionStrings["euroConn"].ConnectionString);
				}
				
                dc.Close(); dc.Dispose();
                throw new Exception(ex.Message);
            }
        }


       public int editarMedicoLabo(string codLab,int idMedico,string nombre,string apellido,
			string mn, string mp, string idEspecialidad)
        {
            int resultado = -1;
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
                                     },
                                  new SqlParameter
                                     {
                                         SqlDbType = SqlDbType.Int,
                                         Direction = ParameterDirection.Input,
                                         ParameterName = "@idMedico",
                                         Value = idMedico
                                     },
                                  new SqlParameter
                                     {
                                         SqlDbType = SqlDbType.VarChar,
                                         Direction = ParameterDirection.Input,
                                         ParameterName = "@nombre",
                                         Value = nombre
                                     },
                                  new SqlParameter
                                     {
                                         SqlDbType = SqlDbType.VarChar,
                                         Direction = ParameterDirection.Input,
                                         ParameterName = "@apellido",
                                         Value = apellido
                                     },
                                  new SqlParameter
                                     {
                                         SqlDbType = SqlDbType.VarChar,
                                         Direction = ParameterDirection.Input,
                                         ParameterName = "@mn",
                                         Value = mn
                                     },
                                  new SqlParameter
                                     {
                                         SqlDbType = SqlDbType.VarChar,
                                         Direction = ParameterDirection.Input,
                                         ParameterName = "@mp",
                                         Value = mp
                                     },
                                  new SqlParameter
                                     {
                                         SqlDbType = SqlDbType.Int,
                                         Direction = ParameterDirection.Input,
                                         ParameterName = "@idEspecialidad",
                                         Value = idEspecialidad
                                     }
                                 };
                    command.Parameters.AddRange(parametros);

                    command.CommandText = "editMedicoEnLabo";
                    lector = command.ExecuteReader();

                    while (lector.Read())
                    {
                        resultado = int.Parse(lector[0].ToString());
                    }
                    lector.Close();
                    lector.Dispose();

                    dc.Close(); dc.Dispose();
                    return resultado;
                }
            }
            catch (Exception ex)
            {
                dc = new System.Data.SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings["dermoConn"].ConnectionString);
                dc.Close(); dc.Dispose();
                throw new Exception(ex.Message);
            }
        }

}