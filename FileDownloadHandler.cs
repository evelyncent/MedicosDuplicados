using System;
using System.IO;
using System.Web;


    public class FileDownloadHandler : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            try
            {
                string filePath = context.Request.QueryString["filePath"];
                if (!string.IsNullOrEmpty(filePath) && System.IO.File.Exists(filePath))
                {
                    context.Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    context.Response.AppendHeader("Content-Disposition", "attachment; filename=" + System.IO.Path.GetFileName(filePath));
                    context.Response.TransmitFile(filePath);
                    context.Response.End();
                }
                else
                {
                    throw new FileNotFoundException("File not found: " + filePath);
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
            }
        }

        public bool IsReusable
        {
            get { return false; }
        }
    }
