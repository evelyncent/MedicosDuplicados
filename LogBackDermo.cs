using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// LOGS DE BACK DERMO
/// </summary>
public class LogBackDermo
{
	public enum TipoLog
	{
		DEBUG,
		INFO,
		AVISO,
		ERROR,
		CRITICAL
	}
	
	public long idLog { get; set; }
	public DateTime fecha { get; set; }
	public string descripcion { get; set; }
	public string usuario { get; set; }
	public string codLab { get; set; }
	public TipoLog tipo { get; set; } //DEBUG, INFO, AVISO, ERROR, CRITICAL, 
		

    public LogBackDermo(DateTime fecha, string descripcion, string usuario, string codLab, TipoLog tipo)
    {
		this.fecha = fecha;
		this.descripcion = descripcion;
		this.usuario = usuario;
		this.codLab = codLab;
		this.tipo = tipo;
    }
	
    public LogBackDermo(){}
	
        /*public virtual void CastDR(IDataReader dr)
        {
            try
            {
                if (dr["cantReg"] is System.DBNull)
                {
                    this.cantReg = 0;
                }
                else
                {
                    this.cantReg =  (int)dr["cantReg"];
                }

                if (dr["Row"] is System.DBNull)
                {
                    this.Row = 0;
                }
                else
                {
                    this.Row = (int)dr["Row"];
                }

                if (dr["codLab"] is System.DBNull)
                {
                    this.codLab = "";
                }
                else
                {
                    this.codLab = dr["codLab"].ToString();
                }
                if (dr["codigoEnLab"] is System.DBNull)
                {
                    this.codigoEnLab = "";
                }
                else
                {
                    this.codigoEnLab = (string)dr["codigoEnLab"];
                }
                if (dr["apellido"] is System.DBNull)
                {
                    this.apellido = "";
                }
                else
                {
                    this.apellido = (string)dr["apellido"];
                }
                if (dr["nombre"] is System.DBNull)
                {
                    this.nombre = "";
                }
                else
                {
                    this.nombre = (string)dr["nombre"];
                }
                if (dr["numMatriculaN"] is System.DBNull)
                {
                    this.numMatriculaN = "";
                }
                else
                {
                    this.numMatriculaN = (string)dr["numMatriculaN"];
                }
                if (dr["numMatriculaP"] is System.DBNull)
                {
                    this.numMatriculaP = "";
                }
                else
                {
                    this.numMatriculaP = (string)dr["numMatriculaP"];
                }
                if (dr["idEspecialidad"] is System.DBNull)
                {
                    this.idEspecialidad = 0;
                }
                else
                {
                    this.idEspecialidad =  (int)dr["idEspecialidad"];
                }
                if (dr["email"] is System.DBNull)
                {
                    this.email = "";
                }
                else
                {
                    this.email = (string)dr["email"];
                }
                if (dr["codigo"] is System.DBNull)
                {
                    this.codigo = "";
                }
                else
                {
                    this.codigo = (string)dr["codigo"];
                }
                if (dr["APM"] is System.DBNull)
                {
                    this.APM = "";
                }
                else
                {
                    this.APM = (string)dr["APM"];
                }
                if (dr["idMedico"] is System.DBNull)
                {
                    this.idMedico = 0;
                }
                else
                {
                    this.idMedico =  (int)dr["idMedico"];
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }*/
}