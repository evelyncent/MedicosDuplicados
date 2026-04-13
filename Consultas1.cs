using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;


public class Consultas1
{

    /*public IList<Medico> selectMedico(string cod_lab)
    {
        Medico item = new Medico();
        SqlConnection dc;
        dc = new System.Data.SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings["AvanterBI"].ConnectionString);

        try
        {

            //IDataReader lector;
            SqlCommand command = new SqlCommand();
            command.CommandType = CommandType.StoredProcedure;
            using (dc)
            {
                dc.Open();
                var parametros = new SqlParameter[]
                             {
                                      new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@cod_lab",
                                             Value = cod_lab
                                         }
                             };

                command.Connection = dc;
                command.Parameters.AddRange(parametros);
                command.CommandText = "WS_asignacionElvisISDIN";
                command.ExecuteNonQuery();

                //IList<Medico> listaMedico;
                //listaMedico = new List<Medico>();
                //while (lector.Read())
                //{
                //    item = new Medico();
                //    item.CastDR(lector);
                //    listaMedico.Add(item);
                //}
                //lector.Close();
                //lector.Dispose();

                dc.Close(); dc.Dispose();
                //return listaMedico;
            }
        }
        catch (Exception ex)
        {

            dc.Close();
            dc.Dispose();

            Utiles.log("proc_actPreciosProd" + ex.Message);
            throw;
        }
    }*/
    public static string AsignacionMedico(int codMedico, string apm, string apellido, string nombre, string especialidad,
    string localidad, string provincia, string matProv, string matNac, int codvisitador)

    {
        string item = "";
        SqlConnection dc;
        dc = new System.Data.SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings["AvanterConn"].ConnectionString);

        try
        {

            //IDataReader lector;
            SqlCommand command = new SqlCommand();
            command.CommandType = CommandType.StoredProcedure;
            using (dc)
            {
                dc.Open();
                var parametros = new SqlParameter[]
                             {
                                        new SqlParameter
                                        {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@cod_laboratorio",
                                             Value = 5060

                                        },
                                        new SqlParameter
                                        {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@tarjeta",
                                             Value = ""

                                        },
                                        new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@apm",
                                             Value = apm
                                         },
                                        new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@nombreMedico",
                                             Value = nombre
                                         },

                                        new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.Int,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@codigoMedico",
                                             Value = codMedico
                                         },
                                        new SqlParameter
                                        {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@codigoVisitador",
                                             Value = codvisitador

                                        },
                                        new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@apellidoMedico",
                                             Value = apellido
                                         },
                                        new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@medico_provincia",
                                             Value = provincia
                                         },
                                        new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@medico_localidad",
                                             Value = localidad
                                         },
                                        new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@matNac",
                                             Value = matNac
                                         },
                                        new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@matProv",
                                             Value = matProv
                                         },
                                            new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@esp_pri",
                                             Value = especialidad
                                         },

                                             new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@esp_sec",
                                             Value = "-"
                                         },
                                             new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@zona",
                                             Value = "-"
                                         },
                                             new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@sup",
                                             Value = "-"
                                         },
                                             new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@piramide_bdf",
                                             Value = "-"
                                         },
                                             new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@tipo",
                                             Value = "-"
                                         },
                                             new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@categoria",
                                             Value = "-"
                                         },
                                             new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@potencial",
                                             Value = "-"
                                         },
                                             new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.Float,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@visitas",
                                             Value = 0.00
                                         },
                                             new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@etiquetaApm",
                                             Value = "-"
                                         },
                                             new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@origen",
                                             Value = "-"
                                         },
                                             new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@tipo_practica",
                                             Value = "-"
                                         }


                             };

                command.Connection = dc;
                command.Parameters.AddRange(parametros);
                command.CommandText = "WS_asignacionElvisISDIN";
                command.ExecuteNonQuery();


                //if (lector.Read())
                //{
                //    item = lector[0].ToString();
                //}
                //lector.Close();
                //lector.Dispose();

                //dc.Close(); dc.Dispose();
                return item;
            }
        }
        catch (Exception ex)
        {

            dc.Close();
            dc.Dispose();
            //Utiles.log("WS_asignacionElvisISDIN" + ex.Message);
            return ex.Message;

        }
    }

}