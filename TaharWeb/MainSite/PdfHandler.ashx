<%@ WebHandler Language="C#" Class="PdfHandler" %>

using System;
using System.Web;
using System.IO;

public class PdfHandler : IHttpHandler {

    public void ProcessRequest(HttpContext context)
    {

        string fullPath = context.Request.QueryString["fullPath"];

        if (string.IsNullOrEmpty(fullPath))
        {
            context.Response.StatusCode = 400;
            context.Response.Write("Missing file Path.");
            return;
        }
        string fullPathDecoded = HttpUtility.UrlDecode(fullPath);
        fullPath = fullPathDecoded.Replace('/', '\\');


        if (!File.Exists(fullPath))
        {
            context.Response.StatusCode = 404;
            context.Response.Write("Pdf not found.");
            return;
        }
        string fileName = Path.GetFileName(fullPath);

        context.Response.ContentType = "application/pdf";
        context.Response.AddHeader("Content-Disposition", "inline; filename=" + fileName);

        byte[] fileBytes = File.ReadAllBytes(fullPath);
        context.Response.BinaryWrite(fileBytes);

    }

    public bool IsReusable {get{return false;}}

}