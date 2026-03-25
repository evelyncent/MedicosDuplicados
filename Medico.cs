using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// Listado medicos Dermo
/// </summary>
public class Medico
{
    public string codLab { get; set; }
    public string codigoEnLab { get; set; }
    public string apellido { get; set; }
    public string nombre { get; set; }
    public string numMatriculaN { get; set; }
    public string numMatriculaP { get; set; }
    public int idEspecialidad { get; set; }
    public string email { get; set; }
    public string codigo { get; set; }
    public string APM { get; set; }
    public int idMedico { get; set; }
    public string DNI { get; set; }
	public int? recetasUtilizadas { get; set; }
	public int idProvincia { get; set; }
    public string localidad { get; set; }
	public string direccion { get; set; }
	public string celular { get; set; }
	public DateTime? fechaUltRta { get; set; }
    public Medico()
    {
        this.codLab = "";
        this.apellido = "";
        this.nombre = "";
        this.numMatriculaN = "";
        this.numMatriculaP = "";
        this.codigoEnLab = "";
		this.idEspecialidad = 0;
        this.email = "";
        this.codigo = "";
        this.APM = "";
        this.idMedico = 0;
		this.DNI = "";
		this.recetasUtilizadas = 0;
        this.idProvincia = 0;
        this.localidad = "";
        this.direccion = "";
        this.celular = "";
        this.fechaUltRta = null;
    }

        public virtual void CastDR(IDataReader dr)
        {
            try
            {
				if (ColumnExists(dr, "codLab")){
					this.codLab = dr["codLab"] != DBNull.Value ? dr["codLab"].ToString() : "";
				}
				
				if (ColumnExists(dr, "codigoEnLab")){
					this.codigoEnLab = dr["codigoEnLab"] != DBNull.Value ? dr["codigoEnLab"].ToString() : "";
				}

				if (ColumnExists(dr, "apellido")){
					this.apellido = dr["apellido"] != DBNull.Value ? dr["apellido"].ToString() : "";
				}

				if (ColumnExists(dr, "nombre")){
					this.nombre = dr["nombre"] != DBNull.Value ? dr["nombre"].ToString() : "";
				}

				if (ColumnExists(dr, "numMatriculaN")){
					this.numMatriculaN = dr["numMatriculaN"] != DBNull.Value ? dr["numMatriculaN"].ToString() : "";
				}

				if (ColumnExists(dr, "numMatriculaP")){
					this.numMatriculaP = dr["numMatriculaP"] != DBNull.Value ? dr["numMatriculaP"].ToString() : "";
				}

				if (ColumnExists(dr, "idEspecialidad")){
					this.idEspecialidad = dr["idEspecialidad"] != DBNull.Value ? (int)dr["idEspecialidad"] : 0;
				}
				
				if (ColumnExists(dr, "email")){
					this.email = dr["email"] != DBNull.Value ? dr["email"].ToString() : "";
				}

				if (ColumnExists(dr, "codigo")){
					this.codigo = dr["codigo"] != DBNull.Value ? dr["codigo"].ToString() : "";
				}

				if (ColumnExists(dr, "APM")){
					this.APM = dr["APM"] != DBNull.Value ? dr["APM"].ToString() : "";
				}
				
				if (ColumnExists(dr, "idMedico")){
					this.idMedico = dr["idMedico"] != DBNull.Value ? (int)dr["idMedico"] : 0;
				}
				
				if (ColumnExists(dr, "DNI")){
					this.DNI = dr["DNI"] != DBNull.Value ? dr["DNI"].ToString() : "";
				}

				if (ColumnExists(dr, "recetasUtilizadas")){
					this.recetasUtilizadas = dr["recetasUtilizadas"] != DBNull.Value ? (int)dr["recetasUtilizadas"] : 0;
				}

				if (ColumnExists(dr, "idProvincia")){
					this.idProvincia = dr["idProvincia"] != DBNull.Value ? (int)dr["idProvincia"] : 0;
				}

				if (ColumnExists(dr, "localidad")){
					this.localidad = dr["localidad"] != DBNull.Value ? dr["localidad"].ToString() : "";
				}

				if (ColumnExists(dr, "direccion")){
					this.direccion = dr["direccion"] != DBNull.Value ? dr["direccion"].ToString() : "";
				}

				if (ColumnExists(dr, "celular")){
					this.celular = dr["celular"] != DBNull.Value ? dr["celular"].ToString() : "";
				}
				
				if (ColumnExists(dr, "fechaUltRta"))
				{
					this.fechaUltRta = dr["fechaUltRta"] != DBNull.Value ? (DateTime?)dr["fechaUltRta"] : null;
				}

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
		
		private bool ColumnExists(IDataReader dr, string columnName)
		{
			for (int i = 0; i < dr.FieldCount; i++)
			{
				if (dr.GetName(i).Equals(columnName, StringComparison.InvariantCultureIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}
}