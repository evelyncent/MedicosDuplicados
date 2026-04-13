using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;


    public class Consultas
    {
   
        public IList<Producto> selectProducto(string cod_lab)
        {
            Producto item = new Producto();
            SqlConnection dc;
            dc = new System.Data.SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings["AvanterBI"].ConnectionString);

            try
            {

                IDataReader lector;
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
                    command.CommandText = "proc_selectProducto";
                    lector = command.ExecuteReader();

                    IList<Producto> lista;
                    lista = new List<Producto>();

                    while (lector.Read())
                    {
                        item = new Producto();
                        //item.CastDR(lector);
                        //lista.Add(item);
                    }
                    lector.Close();
                    lector.Dispose();

                    dc.Close(); dc.Dispose();
                    return lista;
                }
            }
            catch (Exception ex)
            {

                dc.Close();
                dc.Dispose();

                //Utiles.log("proc_actPreciosProd" + ex.Message);
                throw;
            }
        }
          public static string ActPrecios(string ean,decimal precio,string cod_lab,string usr,int simula)
        {
            string item = "";
            SqlConnection dc;
            dc = new System.Data.SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings["AvanterConn"].ConnectionString);
            
            try
            {

                IDataReader lector;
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
                                             ParameterName = "@cod_barras",
                                             Value = ean
                                         },
                                          new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@cod_laboratorio",
                                             Value = cod_lab
                                         },
                                            new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.Decimal,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@precio",
                                             Value = precio
                                         },
                                            new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@usr",
                                             Value = usr
                                         },
                                            new SqlParameter
                                         {
                                             SqlDbType = SqlDbType.VarChar,
                                             Direction = ParameterDirection.Input,
                                             ParameterName = "@simula",
                                             Value = simula
                                         }
                                 };

                    command.Connection = dc;
                    command.Parameters.AddRange(parametros);
                    command.CommandText = "proc_actPreciosProd";
                    lector = command.ExecuteReader();


                    if (lector.Read())
                    {
                        item = lector[0].ToString();
                    }
                    lector.Close();
                    lector.Dispose();

                    dc.Close(); dc.Dispose();
                    return item;
                }
            }
            catch (Exception ex)
            {

                dc.Close();
                dc.Dispose();
                //Utiles.log("proc_actPreciosProd" + ex.Message);
                return ex.Message;
             
            }
        }

    }

