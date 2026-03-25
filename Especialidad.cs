using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// Listado ESPECIALIDADES
/// </summary>
public class Especialidad
{
    public int idEspecialidad { get; set; }
    public string nombre { get; set; }

    public Especialidad()
    {
        this.idEspecialidad = 0;
        this.nombre = "";
    }

        public virtual void CastDR(IDataReader dr)
        {
            try
            {
                if (dr["idEspecialidad"] is System.DBNull)
                {
                    this.idEspecialidad = 0;
                }
                else
                {
                    this.idEspecialidad =  (int)dr["idEspecialidad"];
                }


                if (dr["nombre"] is System.DBNull)
                {
                    this.nombre = "";
                }
                else
                {
                    this.nombre = dr["nombre"].ToString();
                }
                
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
}