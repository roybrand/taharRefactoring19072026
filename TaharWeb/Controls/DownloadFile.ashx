<%@ WebHandler Language="C#" Class="DownloadFile" %>

using System;
using System.Web;
using System.IO;
using System.Configuration;
public class DownloadFile : IHttpHandler {

    public void ProcessRequest (HttpContext context) {
        string filePath = context.Request.QueryString["file"];
        string path = ConfigurationManager.AppSettings["FDPDFForms"] + filePath;
        //string networkPath = @"\\clalit\dfs$\RiskAnalysisFiles\MisradBriutTest\" + filePath;
        if(System.IO.File.Exists(path)) {
            context.Response.ContentType = "application/pdf";
            context.Response.AddHeader("Content-Disposition", "inline; filename=" + Path.GetFileName(filePath));
            context.Response.TransmitFile(path); // Use TransmitFile for more efficient file streaming
            context.Response.End();

        } else {
            context.Response.StatusCode = 404;
            context.Response.End();
        }
    }

    public bool IsReusable {
        get {
            return false;
        }
    }

}