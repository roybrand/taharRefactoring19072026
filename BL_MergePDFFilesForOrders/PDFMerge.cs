using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.IO;
using System.Configuration;
using OTWebService = BL_MergePDFFilesForOrders.wsOTFilesUpload;
using System.Xml.Serialization;
using EasyPDFProcessor;
using System.Data.SqlClient;

namespace BL_MergePDFFilesForOrders
{
    
    public class PDFMerge
    {
        dlPDFManage objMerge;
        long LogID;
        public PDFMerge()
        {
            objMerge = new dlPDFManage();
        }

        private void WriteToFileProcessingLog(string exception, int orderRowId, long fileLength, string fileName, int requirementID, string filePath)
        {
            string connectionString = ConfigurationManager.AppSettings["connectionString"]; //ConfigurationManager.AppSettings["connectionString"];// "MKSQLT131\\INSTANCE01;Initial Catalog=Tahar;Integrated Security=True;"; // Replace with your connection string
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("INSERT INTO FileProcessingLog (DateCreated, FileLength, Exception, OrderRowId, FileName, RequirementID, FilePath) VALUES (@DateCreated, @FileLength, @Exception, @OrderRowId, @FileName, @RequirementID, @FilePath)", connection))
                {
                    command.Parameters.AddWithValue("@DateCreated", DateTime.Now);
                    command.Parameters.AddWithValue("@FileLength", fileLength);
                    command.Parameters.AddWithValue("@exception", exception);
                    command.Parameters.AddWithValue("@OrderRowId", orderRowId);
                    command.Parameters.AddWithValue("@FileName", fileName);
                    command.Parameters.AddWithValue("@RequirementID", requirementID);
                    command.Parameters.AddWithValue("@FilePath", filePath);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void LogFileCopy(string fromPath, string toPath)
        {
            string connectionString = ConfigurationManager.AppSettings["connectionString"]; //ConfigurationManager.AppSettings["connectionString"];// "MKSQLT131\\INSTANCE01;Initial Catalog=Tahar;Integrated Security=True;"; // Replace with your connection string
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("INSERT INTO OpenTextImportLog (fromsourcepath, tosourcepath, datetimecopied) VALUES (@fromPath, @toPath, @dateTime)", connection))
                {
                    command.Parameters.AddWithValue("@fromPath", fromPath);
                    command.Parameters.AddWithValue("@toPath", toPath);
                    command.Parameters.AddWithValue("@dateTime", DateTime.Now);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void RunPDFMergeProccess()
        {

            LogID=objMerge.WriteToLog(1,0); //  begin proccess;
            if (LogID > 0)
            {
                DataSet dsResult = objMerge.GetPDFilesForMerge();
                string FilePath = dsResult.Tables[0].Rows[0]["TargetPDFDirectory"].ToString();
                string FinalPDFFile = "";
                PDFProcessor processor = new PDFProcessor();
                foreach (DataRow TZRow in dsResult.Tables[1].Rows)
                {
                    long TZnumber = 0;int OrderRowID = 0;
                    long.TryParse(TZRow["ClientID"].ToString(), out TZnumber);
                    int.TryParse(TZRow["OrderRowID"].ToString(), out OrderRowID);
                  
                    if (TZnumber > 0 && OrderRowID > 0)
                    {
                        
                        int requirementId = 0;
                        DataRow[] PDFFilesFoOrder = dsResult.Tables[2].Select("ClientID="+ TZnumber+ " and OrderRowID=" + OrderRowID );
                        long length = 0;

                        if (PDFFilesFoOrder[0]["PdfFileName"] != null)
                        {
                            try
                            {
                                // Try to get the file length
                                length = new System.IO.FileInfo(PDFFilesFoOrder[0]["PdfFileName"].ToString()).Length;
                                
                            }
                            catch (System.IO.FileNotFoundException)
                            {
                               
                                length = 0; // You can set length to 0 or handle it however you'd like
                                WriteToFileProcessingLog("file system in " + PDFFilesFoOrder[0]["PdfFileName"].ToString() + "Doesnt exist", OrderRowID, length, TZRow["TargetPDFFileName"].ToString(), requirementId, FilePath);
                            }
                            catch (Exception ex)
                            {
                                // Optionally handle other exceptions
                                
                                length = 0; // Optional: Set to a default value if any other exception occurs
                            }
                        }

                        
                        WriteToFileProcessingLog("Merge uisng tz number", OrderRowID, length, TZRow["TargetPDFFileName"].ToString(), requirementId, FilePath);
                        if (PDFFilesFoOrder.Length > 0)
                        {
                            string[] PDFTempFilesList = new string[PDFFilesFoOrder.Length];
                            FinalPDFFile = "";
                            for (int i = 0; i < PDFFilesFoOrder.Length; i++)
                            {
                                PDFTempFilesList[i] = PDFFilesFoOrder[i]["PDFFileName"].ToString();
                            }
                            if (PDFTempFilesList.Length > 0)
                            {
                                try
                                {


                                    FinalPDFFile = TZRow["TargetPDFFileName"].ToString();//"K"+TZRow["ClientID"].ToString()+ TZRow["CheckDigit"].ToString()+ TZRow["BLOrderRowNumber"].ToString()+
                                                 //TZRow["BLCartisCode"].ToString().Trim() + TZRow["BLRequesterCode"].ToString()+ TZRow["GimlaCode"].ToString()+".pdf";
                                    processor.MergeBatch(PDFTempFilesList, FilePath + FinalPDFFile);
                                   WriteToFileProcessingLog("UpdateMergedFileForOrder before" , OrderRowID, length, TZRow["TargetPDFFileName"].ToString(), requirementId, FilePath);
                                    objMerge.UpdateMergedFileForOrder(OrderRowID, FilePath + FinalPDFFile);
                                    WriteToFileProcessingLog("UpdateMergedFileForOrder after" , OrderRowID, length, TZRow["TargetPDFFileName"].ToString(), requirementId, FilePath);
                                    for (int i = 0; i < PDFTempFilesList.Length; i++)
                                    {
                                        if (File.Exists(PDFTempFilesList[i]))
                                            File.Delete(PDFTempFilesList[i]);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    WriteToFileProcessingLog("UpdateMergedFileForOrder exception"+ex.Message.ToString(), OrderRowID, length, TZRow["TargetPDFFileName"].ToString(), requirementId, FilePath);

                                }
                                // send merged file to OT 5.11.20
                                try
                                {
                                    string FilePathToSend = ConfigurationManager.AppSettings["OTUploadTargetDir"];
                                    File.Copy(FilePath + FinalPDFFile, FilePathToSend + FinalPDFFile);
                                    LogFileCopy(FilePath + FinalPDFFile, FilePathToSend + FinalPDFFile);
                                    WriteToFileProcessingLog("before file SendingProccess ", OrderRowID, length, TZRow["TargetPDFFileName"].ToString(), requirementId, FilePath);
                                    SendingProccess(TZRow, FilePathToSend, FinalPDFFile);
                                    WriteToFileProcessingLog("after  file SendingProccess", OrderRowID, length, TZRow["TargetPDFFileName"].ToString(), requirementId, FilePath);
                                }
                                catch (Exception ex)
                                {

                                    WriteToFileProcessingLog("exception SendingProccess " + ex.Message.ToString(), OrderRowID, length, TZRow["TargetPDFFileName"].ToString(), requirementId, FilePath);
                                }

                            }
                        }
                    }
                }
                objMerge.WriteToLog(2,LogID); //  end proccess;
            }

        }


        private  void SendingProccess(DataRow CurrentDocRow, string  FilePathToSend, string FileName)
        {
            long NewOTGUID = 0;
           
            //send to OT WService
            if (File.Exists(FilePathToSend + FileName))
            {
                //System.ServiceModel.EndpointAddress wsAddress = new System.ServiceModel.EndpointAddress(ConfigurationManager.AppSettings["WSURL"]);
                //System.ServiceModel.BasicHttpsBinding Bind = new System.ServiceModel.BasicHttpsBinding(System.ServiceModel.BasicHttpsSecurityMode.Transport);
                //Bind.Security.Transport.ClientCredentialType = System.ServiceModel.HttpClientCredentialType.Certificate;

                OTWebService.HandleCsFilesClient myClient = new OTWebService.HandleCsFilesClient("BasicHttpBinding_IHandleCsFiles");  //new OTWebService.HandleCsFilesClient(Bind, wsAddress);   //

                OTWebService.UploadResponse Response = new OTWebService.UploadResponse();
                OTWebService.ClalitCategoryAttrs Request = new OTWebService.ClalitCategoryAttrs();

                Request.PatientID = CurrentDocRow["ClientID"].ToString();
                Request.CheckDigit = int.Parse(CurrentDocRow["CheckDigit"].ToString());
                Request.PatientFirstName = CurrentDocRow["FirstName"].ToString();
                Request.PatientLastName = CurrentDocRow["LastName"].ToString();
                Request.Discipline = CurrentDocRow["Discipline"].ToString();

                Request.ProfsnCode = CurrentDocRow["MedProfession"].ToString();
                Request.ClinicCode = int.Parse(CurrentDocRow["ClinicCode"].ToString());
                Request.ClinicName = CurrentDocRow["ClinicName"].ToString();

                Request.SystemName = ConfigurationManager.AppSettings["SystemName"];
                Request.SystemCode = int.Parse(ConfigurationManager.AppSettings["SystemCode"]);
                Request.DocTypeCode = CurrentDocRow["LetterTypeGroup"].ToString();

                Request.FileExGuid = CurrentDocRow["OrderRowNumber"].ToString();


                Request.RamatHisayonCode = CurrentDocRow["isProtected"].ToString();
                Request.DocCreateDate = DateTime.Now;
                Request.TXT4 = "";

                try
                {
                    string FilePathOTFormat = FilePathToSend;
                    // XmlSerializer xmlSerializer = new XmlSerializer(typeof(OTWebService.ClalitCategoryAttrs));
                    // xmlSerializer.Serialize(new FileStream(FilePathOTFormat+"RequestOT"+DateTime.Now.ToString("ddmmyyyy_HHmmss")+".xml", FileMode.CreateNew), Request);

                    Response = myClient.UploadFile(Request, FilePathOTFormat, FileName, ConfigurationManager.AppSettings["ApplicationUser"]);
                    myClient.Close();

                    if (Response.StatusCode == 0)  // success 
                    {
                        NewOTGUID = Response.OpenTextID;

                        // for get fiel from OT  -  use in TaharWEB 
                        //OTWebService.DownloadResponse ResponseDown = new OTWebService.DownloadResponse();
                        //  ResponseDown = myClient.DownloadFileByOTNodeID(NewOTGUID);
                        //  byte [] FileResult= ResponseDown.FileStream;
                        //  context.Response.OutputStream.Write(FileResult, 0, FileResult.Length);
                    }
                }
                catch (Exception er)
                {
                    NewOTGUID = 0;
                }
            }



            //check if proccess was success 
            if (NewOTGUID > 0)
            { // write to doc table 
                objMerge.UpdateDocsPropsinDB(CurrentDocRow, FileName, NewOTGUID);
                if (File.Exists(FilePathToSend + FileName))
                    File.Delete(FilePathToSend + FileName);
            }

        }


    }
}
