using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using System.Web.Services;

public partial class MasterAvanter : System.Web.UI.MasterPage
{
    //string[] vVariables_Session;
    void Page_Init(object sender, EventArgs e)
    {
        //Response.AppendHeader("Cache-Control", "no-cache, no-store, must-revalidate"); // HTTP 1.1.
        //Response.AppendHeader("Pragma", "no-cache"); // HTTP 1.0.
        //Response.AppendHeader("Expires", "0"); // Proxies.             

        //Response.Expires = 0;
        //Response.Cache.SetNoStore();
        //Response.Cache.SetCacheability(HttpCacheability.NoCache);
        //Response.Cache.SetExpires(DateTime.UtcNow.AddYears(-1));

        //string MyToken = Variables_Session[0];

        //if (MyToken == null)
        //{
        //    Response.Redirect("login.aspx");
        //}
        //if (MyToken == "-3")
        //{
        //    Response.Redirect("login.aspx");
        //}
        //else
        //{
                
        //}
    }
  
    //public string[] Variables_Session
    //{
    //    get
    //    {
    //        if (vVariables_Session == null)
    //            validaToken();

    //        return vVariables_Session;
    //    }
    //}
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Membership.GetUser() == null)
        //{
        //    Response.Redirect("login.aspx");

        //}
    }
    //string validaToken()
    //{
    //    Consultas srv = new Consultas();
    //    HttpCookie cookie = Request.Cookies["gs_session_token"];
    //    Web_token token = new Web_token();
    //    //array donde guardo todos los datos de la sesion
    //    vVariables_Session = new string[10];

    //    if (cookie != null)
    //    {
    //        token = srv.SelectToken(cookie.Value);

    //        if (token.IDToken != "")
    //        {

    //            //si la sesion expiro por mas de 15mins de inactividad...
    //            if (DateTime.UtcNow.Subtract(token.LastUpdated).Minutes > 15)
    //            {
    //                vVariables_Session[0] = null; // "-3";

    //            }
    //            else
    //            {
    //                UpdateToken(cookie.Value.ToString());
    //                vVariables_Session[0] = token.IDToken; //IDToken
    //                vVariables_Session[1] = token.Codigo; //Codigo - Usuario
    //                vVariables_Session[2] = token.LoginTime.ToString(); //hora de Login
    //                vVariables_Session[3] = token.LastUpdated.ToString(); //hora del Ultimo acceso al sistema
    //                vVariables_Session[4] = token.IP; //IP
    //                vVariables_Session[5] = token.Nombre; //Nombre
    //                vVariables_Session[6] = token.id_xperfil.ToString(); //ID XPERFIL
    //                vVariables_Session[7] = token.Cod_Laboratorio; //Codigo de Laboratorio

    //            }
    //        }

    //    }
    //    return token.IDToken;
    //}
    //void UpdateToken(string token)
    //{

    //    DateTime org = DateTime.UtcNow;
    //    DateTime truncatedDateTime = new DateTime(org.Year, org.Month, org.Day, org.Hour, org.Minute, org.Second);

    //    Actualizacion srv = new Actualizacion();
    //    if (srv.updateToken(token, truncatedDateTime) != "0")
    //    {
    //        Utiles.log("Error actualizando token " + token);
    //        throw new Exception("Error actualizando token");

    //    }
    //    else
    //    {
    //        vVariables_Session[3] = truncatedDateTime.ToString();
    //    }
    //    if (Request.Cookies["gs_session_token"] != null)
    //    {
    //        token = Request.Cookies["gs_session_token"].Value.ToString();
    //        Response.Cookies["gs_session_token"].Value = token;
    //        Response.Cookies["gs_session_token"].HttpOnly = true;
    //        Response.Cookies["gs_session_token"].Secure = true;

    //        DateTime dtNow = DateTime.Now;
    //        TimeSpan tsMinute = new TimeSpan(0, 0, 90, 0);
    //        Response.Cookies["gs_session_token"].Expires = dtNow + tsMinute;
    //    }
    //}

    protected void LogOut(object sender, EventArgs e)
    {
        // Utilizar el API de OWIN para cerrar la sesión
        //var authenticationManager = HttpContext.Current.GetOwinContext().Authentication;
        //authenticationManager.SignOut();
    
        // Redirigir al usuario a la página de login o a la página principal
        Response.Redirect("/medicos/Account/Login.aspx");
    }
}
   

