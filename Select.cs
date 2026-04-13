using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;

/// <summary>
/// Consumir SP de DERMO
/// </summary>
public class Select
{
    public IList<Medico> getMedicosDermo(string codLab, string codMed, string apellidoMed, string nombreMed, string email)
    {
        Medico item = new Medico();
        SqlConnection dc = new SqlConnection(ConfigurationManager.ConnectionStrings["dermoConn"].ConnectionString);
        try
        {
            SqlCommand command = new SqlCommand("getMedicosPlataformas", dc);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@codLab", codLab);
            command.Parameters.AddWithValue("@codMed", codMed);
            command.Parameters.AddWithValue("@apellido", apellidoMed);
            command.Parameters.AddWithValue("@nombre", nombreMed);
            command.Parameters.AddWithValue("@email", email);

            dc.Open();
            IList<Medico> lista = new List<Medico>();
            using (IDataReader lector = command.ExecuteReader())
            {
                while (lector.Read())
                {
                    item = new Medico();
                    item.CastDR(lector);
                    lista.Add(item);
                }
            }
            return lista;
        }
        catch (Exception ex) { throw new Exception(ex.Message); }
        finally { if (dc.State == ConnectionState.Open) dc.Close(); }
    }

    public IList<Medico> getMedicosCongresos(string codLab, string codMed, string apellidoMed, string nombreMed, int idMedico)
    {
        Medico item = new Medico();
        SqlConnection dc = new SqlConnection(ConfigurationManager.ConnectionStrings["dermoConn"].ConnectionString);
        try
        {
            SqlCommand command = new SqlCommand("getMedicosCongresos", dc);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@codLab", codLab);
            command.Parameters.AddWithValue("@codMed", codMed);
            command.Parameters.AddWithValue("@apellido", apellidoMed);
            command.Parameters.AddWithValue("@nombre", nombreMed);
            command.Parameters.AddWithValue("@idMedico", idMedico);

            dc.Open();
            IList<Medico> lista = new List<Medico>();
            using (IDataReader lector = command.ExecuteReader())
            {
                while (lector.Read())
                {
                    item = new Medico();
                    item.CastDR(lector);
                    lista.Add(item);
                }
            }
            return lista;
        }
        catch (Exception ex) { throw new Exception(ex.Message); }
        finally { if (dc.State == ConnectionState.Open) dc.Close(); }
    }

    public string resetearMedicoLabo(string codLab, int idMedico)
    {
        string resultado = "";
        SqlConnection dc = new SqlConnection(ConfigurationManager.ConnectionStrings["dermoConn"].ConnectionString);
        try
        {
            SqlCommand command = new SqlCommand("resetMedicoEnLabo", dc);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@codLab", codLab);
            command.Parameters.AddWithValue("@idMedico", idMedico);
            dc.Open();

            object obj = command.ExecuteScalar();
            if (obj != null)
            {
                resultado = obj.ToString();
            }
            return resultado;
        }
        catch (Exception ex) { throw new Exception(ex.Message); }
        finally { if (dc.State == ConnectionState.Open) dc.Close(); }
    }

    public IList<Especialidad> getEspecialidades(string codLab)
    {
        SqlConnection dc = new SqlConnection(ConfigurationManager.ConnectionStrings[codLab != "5110" ? "dermoConn" : "euroConn"].ConnectionString);
        try
        {
            SqlCommand command = new SqlCommand("selectEspecialidades", dc);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@codLab", codLab);
            dc.Open();
            IList<Especialidad> lista = new List<Especialidad>();
            using (IDataReader lector = command.ExecuteReader())
            {
                while (lector.Read())
                {
                    Especialidad item = new Especialidad();
                    item.CastDR(lector);
                    lista.Add(item);
                }
            }
            return lista;
        }
        catch (Exception ex) { throw new Exception(ex.Message); }
        finally { if (dc.State == ConnectionState.Open) dc.Close(); }
    }

    public int editarMedicoLabo(string codLab, int idMedico, string nombre, string apellido, string mn, string mp, string idEspecialidad)
    {
        SqlConnection dc = new SqlConnection(ConfigurationManager.ConnectionStrings["dermoConn"].ConnectionString);
        try
        {
            SqlCommand command = new SqlCommand("editMedicoEnLabo", dc);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@codLab", codLab);
            command.Parameters.AddWithValue("@idMedico", idMedico);
            command.Parameters.AddWithValue("@nombre", nombre);
            command.Parameters.AddWithValue("@apellido", apellido);
            command.Parameters.AddWithValue("@mn", mn);
            command.Parameters.AddWithValue("@mp", mp);
            command.Parameters.AddWithValue("@idEspecialidad", idEspecialidad);
            dc.Open();
            return Convert.ToInt32(command.ExecuteScalar());
        }
        catch (Exception ex) { throw new Exception(ex.Message); }
        finally { if (dc.State == ConnectionState.Open) dc.Close(); }
    }

    public Medico getMedicoPorId(int idMedico, string codLab)
    {
        Medico item = null;
        SqlConnection dc = new SqlConnection(ConfigurationManager.ConnectionStrings["dermoConn"].ConnectionString);
        try
        {
            SqlCommand command = new SqlCommand("getMedicoPorId", dc);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@idMedico", idMedico);
            command.Parameters.AddWithValue("@codLab", codLab);
            dc.Open();
            using (IDataReader lector = command.ExecuteReader())
            {
                if (lector.Read())
                {
                    item = new Medico();
                    item.CastDR(lector);
                }
            }
        }
        catch (Exception ex) { throw new Exception(ex.Message); }
        finally { if (dc.State == ConnectionState.Open) dc.Close(); }
        return item;
    }
}

public static class ProcesosDermo
{
    public static bool UnificarRegistrosMedicos(int idPrincipal, int idDuplicado)
    {
        SqlConnection dc = new SqlConnection(ConfigurationManager.ConnectionStrings["dermoConn"].ConnectionString);
        SqlTransaction transaction = null;
        try
        {
            dc.Open();
            transaction = dc.BeginTransaction();
            SqlCommand command = new SqlCommand();
            command.Connection = dc;
            command.Transaction = transaction;
            command.CommandType = CommandType.Text;

            string[] tablas = { "MedicoMensaje", "MedicoApmEnvio", "MedicoApmH", "RecetaEnvio", "MedicoApm", "RecetaCabecera" };
            foreach (string tabla in tablas)
            {
                command.CommandText = "UPDATE " + tabla + " SET idMedico = @idPrincipal WHERE idMedico = @idDuplicado";
                command.Parameters.Clear();
                command.Parameters.AddWithValue("@idPrincipal", idPrincipal);
                command.Parameters.AddWithValue("@idDuplicado", idDuplicado);
                command.ExecuteNonQuery();
            }
            transaction.Commit();
            return true;
        }
        catch (Exception ex)
        {
            if (transaction != null) transaction.Rollback();
            throw new Exception(ex.Message);
        }
        finally { if (dc.State == ConnectionState.Open) dc.Close(); }
    }
}