using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
//using Spire.Pdf;
//using Spire.Pdf.Security;
//using Spire.Pdf.

/// <summary>
/// Summary description for PdfDocUtil
/// </summary>
public class FDPdfDocUtil
{
    //PdfDocument PdfDoc;
    string _PdfPath;

	public FDPdfDocUtil()
	{
    }

	public FDPdfDocUtil(string DocPath)
	{
        //PdfDoc = new PdfDocument();
        //PdfPageBase page = PdfDoc.Pages.Add();
        //PdfDoc.SaveToFile(DocPath, FileFormat.PDF);
        //PdfDoc.Close();
        _PdfPath = DocPath;
    }

    public string PdfPath
    { 
        get
        {
            return _PdfPath;
        }
        set
        {
            _PdfPath = value;
        }
    }

    public bool IsSaved()
    {
        return File.Exists(PdfPath);
    }

    public bool addRequestDocument(string value, string v1, string v2, string v3, string v4)
    {
        throw new NotImplementedException();
    }


    //public int MergePage(List<string> files)
    //{
    //    int p = 0;
    //    PdfDocument []tDoc = new PdfDocument[files.Count];
    //    for (int i = 0; files.Count > i && p < 11; i++)
    //    {
    //        tDoc[i] = new PdfDocument();
    //        try
    //        {
    //            tDoc[i].LoadFromFile(files[i]);
    //            p += tDoc[i].Pages.Count;
    //        }
    //        catch
    //        {
    //            p = 20;
    //            return p;
    //        }
    //    }

    //    if (p > 10)
    //    {
    //        for (int i = 0; files.Count > i; i++)
    //        {
    //            tDoc[i].Close();
    //        }
    //        return p;
    //    }

    //    for (int i = 1; files.Count > i; i++)
    //    {
    //        tDoc[0].AppendPage(tDoc[i]);
    //    }

    //    tDoc[0].SaveToFile(PdfPath, FileFormat.PDF);

    //    //PdfDoc.Close();
    //    for (int i = 0; files.Count > i; i++)
    //    {
    //        tDoc[i].Close();
    //    }
    //    return p;
    //}

    //public void SetSecurity(string fName)
    //{
    //    //Create a pdf document.
    //    PdfDocument doc = new PdfDocument();

    //    // Create one page
    //    PdfPageBase page = doc.Pages.Add();

    //    doc.LoadFromFile(fName);
    //    //doc.SaveToFile
    //    //encrypt
    //    doc.Security.KeySize = PdfEncryptionKeySize.Key128Bit;
    //    doc.Security.OwnerPassword = "442";

    //    //Save pdf file..Replace(".pdf",".klum")
    //    //doc.ViewerPreferences.HideToolbar = true;
    //    //doc.ViewerPreferences.PageMode = PdfPageMode.UseNone;
    //    //doc.ViewerPreferences.HideMenubar = true;

    //    doc.SaveToFile(fName, FileFormat.PDF);
    //    doc.Close();
    //    //File.Delete(fName);



    //PdfDocument pdfile;
    //// Open an existing document. Providing an unrequired password is ignored.
    //PdfDocument document = PdfReader.Open(filename, "some text");

    //PdfSecuritySettings securitySettings = document.SecuritySettings;

    //// Setting one of the passwords automatically sets the security level to 
    //// PdfDocumentSecurityLevel.Encrypted128Bit.
    //securitySettings.UserPassword = "user";
    //securitySettings.OwnerPassword = "owner";

    //// Don't use 40 bit encryption unless needed for compatibility reasons
    ////securitySettings.DocumentSecurityLevel = PdfDocumentSecurityLevel.Encrypted40Bit;

    //// Restrict some rights.
    //securitySettings.PermitAccessibilityExtractContent = false;
    //securitySettings.PermitAnnotations = false;
    //securitySettings.PermitAssembleDocument = false;
    //securitySettings.PermitExtractContent = false;
    //securitySettings.PermitFormsFill = true;
    //securitySettings.PermitFullQualityPrint = false;
    //securitySettings.PermitModifyDocument = true;
    //securitySettings.PermitPrint = false;

    //// Save the document...
    //document.Save(filename);
    //}
}