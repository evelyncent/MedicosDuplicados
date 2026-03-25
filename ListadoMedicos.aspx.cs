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





//using System.Security.Claims;
//using System.Web.Security;

public partial class ListadoMedicos : System.Web.UI.Page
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



    }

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

    [WebMethod]
    public static IList<Medico> getMedicos(string codLab, 
            string codMed, string apellidoMed, string nombreMed, string email,
            int pagActual, int max)
    {

        try{

           Select srv = new Select();
           return srv.getMedicosDermo(codLab,codMed,apellidoMed,nombreMed,email/*,pagActual,max*/);

        }
        catch(Exception ex){
           msjeError("ERROR",ex.Message);
           log("Listado Medicos:  " + ex.Message);
           throw new Exception(ex.Message);
        }
    }

    [WebMethod]
    public static string resetMedicoLabo(string codLab,int idMedico)
    {
        try{

           Select srv = new Select();
           return srv.resetearMedicoLabo(codLab,idMedico);

        }
        catch(Exception ex){
           msjeError("ERROR",ex.Message);
           log("Reset Medico Labo:  " + ex.Message);
           throw new Exception(ex.Message);
        }
    }

    [WebMethod]
    public static int editMedicoLabo(string codLab,int idMedico,string nombre,string apellido,
	string mn, string mp, string idEspecialidad)
    {
        try{

           Select srv = new Select();
           return srv.editarMedicoLabo(codLab,idMedico,nombre,apellido,mn,mp,idEspecialidad);

        }
        catch(Exception ex){
           msjeError("ERROR",ex.Message);
           log("Edit Medico Labo:  " + ex.Message);
           throw new Exception(ex.Message);
        }
    }

    [WebMethod]
    public static IList<Especialidad> getEspecialidades(string codLab)
    {
        try{

           Select srv = new Select();
           return srv.getEspecialidades(codLab);
        }
        catch(Exception ex){
           msjeError("ERROR",ex.Message);
           log("Edit Medico Labo:  " + ex.Message);
           throw new Exception(ex.Message);
        }
    }

}

