<%@ WebHandler Language="C#" Class="ShowManualFile" %>

using System;
using System.IO;      // Required for Path and File operations
using System.Web;

public class ShowManualFile : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        // Retrieve the base directory and file path from the query string
        string baseUrl = context.Request.QueryString["Baseurl"];
        string filePath = context.Request.QueryString["filePath"];
        if (filePath.StartsWith("\\"))
            filePath=filePath.TrimStart('\\');
        
       

        if (string.IsNullOrEmpty(baseUrl) || string.IsNullOrEmpty(filePath))
        {
            context.Response.Write("Error: Baseurl or filePath parameter is missing.");
            return;
        }


        // Combine the base directory and the file path
        string fullPath = Path.Combine(baseUrl, filePath);

        // Check if the file exists at the constructed path
        if (File.Exists(fullPath))
        {
            context.Response.ContentType = "application/pdf";
            context.Response.WriteFile(fullPath);
            context.Response.End();
        }
        else
        {
            context.Response.Write("Error: File not found at " + fullPath);
        }
    }

    public bool IsReusable
    {
        get { return false; }
    }
}
