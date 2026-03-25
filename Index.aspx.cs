using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using System.Data;
using System.Text;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.HtmlControls;

public partial class index : System.Web.UI.Page
{
    private void Page_Error(object sender, EventArgs e)
    {
        // Exception exc = Server.GetLastError();

        ////  Handle specific exception.
        // if (exc is HttpUnhandledException)
        // {
        //     Response.Redirect("listaprecios.aspx");

        // }
        // // Clear the error from the server.
        // Server.ClearError();
        // Response.Redirect("listasPrecios.aspx?Err=s");
    }
    protected void Page_Load(object sender, EventArgs e)
    {
      Response.Redirect("Account/Login.aspx");
    }
  


}