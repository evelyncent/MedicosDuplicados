using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

    public class HojaMedicos
    {
        public string codigoEnLab { get; set; }
        public string apellido { get; set; }
        public string nombre { get; set; }
        public string numMatriculaN { get; set; }
        public string numMatriculaP { get; set; }
        public string Especialidad { get; set; }
        public string email { get; set; }
        public string fecAltaBonos { get; set; }
        public string codDeInv { get; set; }
        public string APM { get; set; }

        public HojaMedicos()
        {
            this.codigoEnLab = "";
            this.apellido = "";
            this.nombre = "";
            this.numMatriculaN = "";
            this.numMatriculaP = "";
            this.Especialidad = "";
            this.email = "";
            this.fecAltaBonos = "";
            this.codDeInv = "";
            this.APM = "";

        }

        public virtual void CastDR(IDataReader dr)
        {
            try
            {
                //if (dr["cantReg"] is System.DBNull)
                //{
                //    this.cantReg = 0;
                //}
                //else
                //{
                //    this.cantReg = (int)dr["cantReg"];
                //}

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

                if (dr["Especialidad"] is System.DBNull)
                {
                    this.Especialidad = "";
                }
                else
                {
                    this.Especialidad = (string)dr["Especialidad"];
                }

                if (dr["email"] is System.DBNull)
                {
                    this.email = "";
                }
                else
                {
                    this.email = (string)dr["email"];
                }

                /*if (dr["fecAltaBonos"] is System.DBNull)
                {
                    this.fecAltaBonos = "";
                }
                else
                {
                    this.fecAltaBonos = (string)dr["fecAltaBonos"];
                }*/

     if (dr["fecAltaBonos"] is System.DBNull)
        {
            this.fecAltaBonos = "";
        }
        else
        {
            DateTime fecha;
            if (DateTime.TryParse(dr["fecAltaBonos"].ToString(), out fecha))
            {
                this.fecAltaBonos = fecha.ToString("yyyy-MM-dd"); // Formato de fecha deseado
            }
            else
            {
                this.fecAltaBonos = dr["fecAltaBonos"].ToString(); // Manejo de error si la fecha no es válida
            }
        }

                if (dr["codDeInv"] is System.DBNull)
                {
                    this.codDeInv = "";
                }
                else
                {
                    this.codDeInv = (string)dr["codDeInv"];
                }

                if (dr["APM"] is System.DBNull)
                {
                    this.APM = "";
                }
                else
                {
                    this.APM = (string)dr["APM"];
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
