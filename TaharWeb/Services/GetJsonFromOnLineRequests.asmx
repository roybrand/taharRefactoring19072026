<%@ WebService Language="C#" Class="GetJsonFromOnLineRequests" %>

using System;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using Newtonsoft.Json;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using Newtonsoft.Json.Linq;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

public class MiktzoaInfo
{
    public int MiktzoaCode { get; set; }
    public int SystemCode { get; set; }
}

public class JsonResponse
{
    public int OnLineOrderNumber { get; set; }
    public DateTime OrderDate { get; set; }
    public int StatusCode { get; set; }
    public long Tznumber { get; set; }
    public int SifratBikoret { get; set; }
    public string Ot_Guid { get; set; }
    public int MosadDemogCode { get; set; }
    public ErrorDetails Error { get; set; }

    public JsonResponse()
    {
        Error = new ErrorDetails();
    }
}

public class ErrorDetails
{
    public int ErrorCode { get; set; }
    public string ErrorDesc { get; set; }
}

public class CustomSqlException : Exception
{
    public int ErrorCode { get; set; }

    public CustomSqlException(int errorCode, string message) : base(message)
    {
        ErrorCode = errorCode;
    }
}

[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class GetJsonFromOnLineRequests : System.Web.Services.WebService
{
    private class ResponseData
    {
        public int ErrorCode { get; set; }
        public string ErrorDesc { get; set; }
    }

    private void CheckRequiredFields(OnlineRequestJson requestJson)
    {
        if (requestJson.RequesterGroup == 0 ||
               string.IsNullOrEmpty(requestJson.IsMosad != null ? requestJson.IsMosad.ToString() : null) ||
               requestJson.MosadDemogCode == 0 ||
               (requestJson.Profession != null && requestJson.Profession.Any(p => p.FileType == 0)) ||
               requestJson.TZnumber == 0 ||
               string.IsNullOrEmpty(requestJson.LastName) ||
               string.IsNullOrEmpty(requestJson.FirstName) ||
               requestJson.OrderDate == default(DateTime) ||
               requestJson.FromDate == default(DateTime) ||
               requestJson.ToDate == default(DateTime) ||
               requestJson.StatusCode == 0 ||
               requestJson.ReceivingDocumentsCode == 0 ||
               requestJson.signature == 0 ||
               requestJson.DeliveryTypeReceive == 0)
        {
            throw new CustomSqlException(23, "שדות חובה לא מולאו");
        }
    }

    private string GenerateResponse(int errorCode, string errorDesc)
    {
        ResponseData responseData = new ResponseData
        {
            ErrorCode = errorCode,
            ErrorDesc = errorDesc
        };

        return JsonConvert.SerializeObject(responseData);
    }

    private void ValidateJsonTypes(string jsonData)
    {
        JObject jsonObj = JObject.Parse(jsonData);

        if(!jsonObj.ContainsKey("parameters"))
        {
            throw new CustomSqlException(22, "Missing 'parameters' in JSON");
        }

        JObject parameters = (JObject)jsonObj["parameters"];

        foreach(var property in typeof(OnlineRequestJson).GetProperties())
        {
            string propertyName = property.Name;

            if(parameters.ContainsKey(propertyName))
            {
                JToken jsonValue = parameters[propertyName];
                Type expectedType = property.PropertyType;
                bool isNullable = expectedType.IsGenericType && expectedType.GetGenericTypeDefinition() == typeof(Nullable<>);

                if(isNullable)
                {
                    expectedType = Nullable.GetUnderlyingType(expectedType);
                }

                if (jsonValue.Type == JTokenType.Null && !isNullable)
                {
                    throw new CustomSqlException(21, "Type mismatch for property " + propertyName + ". Expected: " + expectedType + ", Actual: null.");
                }

                Type actualType = GetTypeFromJTokenType(jsonValue);
                if (expectedType==typeof(long) && actualType==typeof(int))
                {
                    continue;
                }

                if (expectedType != actualType)
                {
                    throw new CustomSqlException(21, "Type mismatch for property " + propertyName + ". Expected: " + expectedType + ", Actual: " + actualType + ".");
                }

            }

        }
    }



    private Type GetIntegerTypeFromValue(JToken token)
    {
        // Check if the token is a number and can fit in an Int32
        if (token.Type == JTokenType.Integer)
        {
            long value = (long)token;

            if (value >= int.MinValue && value <= int.MaxValue)
            {
                return typeof(int);  // Fits within Int32
            }
            else
            {
                return typeof(long); // Treat as Int64
            }
        }

        throw new ArgumentException("Token is not an integer");
    }

    private Type GetTypeFromJTokenType(JToken token)
    {
        switch (token.Type)
        {
            case JTokenType.Integer:
                return GetIntegerTypeFromValue(token);

            case JTokenType.Float:
                return typeof(double);

            case JTokenType.String:
                return typeof(string);

            case JTokenType.Boolean:
                return typeof(bool);

            case JTokenType.Date:
                return typeof(DateTime);

            case JTokenType.Null:
                return typeof(object); // Handle null type

            case JTokenType.Array:
                return typeof(JArray);

            case JTokenType.Object:
                return typeof(JObject);

            default:
                throw new NotImplementedException("Mapping for JTokenType " + token.Type + " is not implemented.");
        }
    }
    private bool checkmissmatchprofession(OnlineRequestJson requestJson, SqlCommand Cmd, SqlConnection connection, int OnLineOrderyear, int generatedIdentityValue, string MosadName, bool isKehila, string addressInfo, string jsonData)
    {
        // Check if the Profession list has a mismatch between FileType and Rownumfiletype
        bool Returnvalue = false;
        if(requestJson.Profession.Count != 0)
        {
            if(requestJson.Profession.Any(p => p.FileType == 0))
            {
                throw new CustomSqlException(23, "FileType cannot be zero or missing.");
            }
            else if(requestJson.Profession.Count != requestJson.Profession.Max(p => p.Rownumfiletype))
            {
                // Log the mismatch to the database
                Cmd.CommandText = @"INSERT INTO OnLineImportOrdersLog
                                    (OnLineOrderNumber, OnLineOrderyear, RequesterGroup, IsMosad, IsKehila, MosadDemogCode, MiktzoaCode, FullTZnumber,
                                    LastName, FirstName, OrderDate, FormType, GeneralComments, ErrorCode,
                                    ReceivingDocumentsCode, ErrorDesc, signature, Status, AddresssendingDocuments, OnlineJison)
                                VALUES
                                    (@OnLineOrderNumber, @OnLineOrderyear, @RequesterGroup, @IsMosad, @IsKehila, @MosadDemogCode, @MiktzoaCode, @FullTZnumber,
                                    @LastName, @FirstName, @OrderDate, @FormType, @GeneralComments, @ErrorCode,
                                    @ReceivingDocumentsCode, @ErrorDesc, @signature, @Status, @AddresssendingDocuments, @OnlineJison)";

                Cmd.Parameters.AddWithValue("@OnLineOrderNumber", generatedIdentityValue);
                Cmd.Parameters.AddWithValue("@OnLineOrderyear", OnLineOrderyear);
                Cmd.Parameters.AddWithValue("@RequesterGroup", requestJson.RequesterGroup);
                Cmd.Parameters.AddWithValue("@IsMosad", requestJson.IsMosad);
                Cmd.Parameters.AddWithValue("@IsKehila", isKehila);
                Cmd.Parameters.AddWithValue("@MosadDemogCode", requestJson.MosadDemogCode);
                Cmd.Parameters.AddWithValue("@MiktzoaCode", DBNull.Value);  // No MiktzoaCode in case of mismatch
                long fullTZnumber = long.Parse(requestJson.TZnumber.ToString() + requestJson.SifratBikoret.ToString());
                Cmd.Parameters.AddWithValue("@FullTZnumber", fullTZnumber);
                Cmd.Parameters.AddWithValue("@LastName", requestJson.LastName);
                Cmd.Parameters.AddWithValue("@FirstName", requestJson.FirstName);
                Cmd.Parameters.AddWithValue("@OrderDate", requestJson.OrderDate);
                Cmd.Parameters.AddWithValue("@FormType", 10);
                Cmd.Parameters.AddWithValue("@GeneralComments", requestJson.Comments);
                Cmd.Parameters.AddWithValue("@ErrorCode", -1); // Error code for mismatch
                Cmd.Parameters.AddWithValue("@ReceivingDocumentsCode", requestJson.ReceivingDocumentsCode);
                Cmd.Parameters.AddWithValue("@ErrorDesc", "Mismatch between FileType and Rownumfiletype");
                Cmd.Parameters.AddWithValue("@signature", requestJson.signature);
                Cmd.Parameters.AddWithValue("@Status", 1);
                Cmd.Parameters.AddWithValue("@AddresssendingDocuments", (object)addressInfo ?? DBNull.Value);
                Cmd.Parameters.AddWithValue("@OnlineJison", jsonData);

                Cmd.ExecuteNonQuery();
                Cmd.Parameters.Clear();
                Returnvalue = true;
            }
        }
        return Returnvalue;
    }

    [WebMethod]
    public string ProcessJson(string jsonData)
    {
        JsonResponse response = new JsonResponse();
        try
        {


            int OnLineOrderNumber;
            int OnLineOrderyear = DateTime.Now.Year;
            bool IsKehila = false;
            string MosadName = "";
            string MiktzoaRowNumber = "0";
            string MiktzoaDesc = "";
            int SugFile;
            bool IsVasarStatus = false;
            string VasarErrorDesc = "";
            string OT_GUID = "";
            string OTFileName = "";
            string PDFFileName = "";

            ValidateJsonTypes(jsonData);

            // Deserialize the JSON data into an instance of OnlineRequestJson
            OnlineRequestWrapper requestWrapper = JsonConvert.DeserializeObject<OnlineRequestWrapper>(jsonData);
            if (requestWrapper.Parameters == null)
            { throw new CustomSqlException(22, "Missing 'parameters' in JSON."); }
            // Extract the nested parameters object
            OnlineRequestJson requestJson = requestWrapper.Parameters; // Validate required fields CheckRequiredFields(requestJson);  
            using (SqlConnection connection = new SqlConnection("Data Source=TaharDBTest\\INSTANCE01;Initial Catalog=Tahar2023_12_04;Integrated Security=True;"))
            {
                try
                {
                    connection.Open();
                }
                catch (SqlException sqlEx)
                {
                    // If there's a database connector error, throw CustomSqlException with error code 1003
                    throw new CustomSqlException(111, "מאגר תער בקופת חולים כללית אינו זמין " + sqlEx.Message);
                }


                //Assume these variables were set in your original code

                int generatedIdentityValueformissmatch = 0;  // Replace with actual value

                IsKehila   = false;
                string addressInfo = null;

                using (SqlCommand Cmd = new SqlCommand())
                {
                    Cmd.Connection = connection;

                    // Check for mismatch between FileType and Rownumfiletype
                    bool result=  checkmissmatchprofession(requestJson, Cmd, connection, OnLineOrderyear, generatedIdentityValueformissmatch, MosadName, IsKehila, addressInfo, jsonData);
                    if (result)
                    {
                        throw new CustomSqlException(1000, "חוסר התאמה בין המקצועות למספר שלהם");
                    }
                    // Your existing logic here...
                }


                //////


                // Check if the record already exists
                response.OrderDate = requestJson.OrderDate;
                response.Tznumber = requestJson.TZnumber;
                response.SifratBikoret = requestJson.SifratBikoret;
                response.Ot_Guid = OT_GUID;
                response.MosadDemogCode = requestJson.MosadDemogCode;
                int MosadDemogCodeConverted = 0;
                int MiktzoaCode = 0;

                if (requestJson.OrderDate == default(DateTime))
                {
                    throw new CustomSqlException(20, "תאריך בקשה לא בפורמט מתאים DD.MM.YYYY ");
                }

                // Validate field formats and lengths
                Dictionary<int, string> fileTypeDescMap = new Dictionary<int, string>();
                Dictionary<int, MiktzoaInfo> fileTypeMap = new Dictionary<int, MiktzoaInfo>();
                CheckRequiredFields(requestJson);
                List<int> miktzoaCodes = new List<int>();
                if (requestJson.Profession != null)
                {
                    SqlCommand Cmd = null;
                    foreach (var profession in requestJson.Profession)
                    {
                        // Extract MiktzoaCode and SystemCode in the previous command
                        int miktzoaCode;
                        int systemCode = 0;

                        using (Cmd = new SqlCommand())
                        {
                            // Check if file type exists
                            Cmd.Parameters.Clear();
                            string checkFileTypeExist = "SELECT COUNT(*) FROM Tbl_SugMiktzotDoctors WHERE MiktzoaCode = @FileType";
                            Cmd.Connection = connection;
                            Cmd.CommandType = CommandType.Text;
                            Cmd.CommandText = checkFileTypeExist;
                            Cmd.Parameters.AddWithValue("@FileType", profession.FileType);
                            try
                            {
                                int existingRecords = (int)Cmd.ExecuteScalar();
                                Cmd.Parameters.Clear();
                                if (existingRecords == 0)
                                {
                                    throw new CustomSqlException(14, "קוד מקצוע/מומחיות לא קיים עבור FileType: " + profession.FileType.ToString());
                                }
                            }
                            catch (SqlException sqlEx) // Timeout error code
                            {
                                if (sqlEx.Number == -2)
                                {
                                    throw new CustomSqlException(111, "מאגר תער בקופת חולים כללית אינו זמין " + sqlEx.Message);
                                }
                            }
                            // End check
                        }

                        // Select FileTypeDesc from Tbl_SugFile where FileType
                        Cmd.CommandType = CommandType.Text;
                        Cmd.CommandText = @"select MiktzoaDesc from Tbl_SugMiktzotDoctors where MiktzoaCode=@FileType";
                        Cmd.Connection = connection;
                        Cmd.Parameters.AddWithValue("@FileType", profession.FileType);

                        try
                        {
                            using (SqlDataReader reader2 = Cmd.ExecuteReader())
                            {
                                if (reader2.Read())
                                {
                                    // Add the FileTypeDesc to the map
                                    fileTypeDescMap.Add(profession.FileType, reader2["MiktzoaDesc"].ToString());
                                    reader2.Close();
                                    Cmd.Parameters.Clear(); // Clear previous parameters
                                }
                            }
                        }
                        catch (SqlException sqlEx) // Timeout error code
                        {
                            if (sqlEx.Number == -2)
                            {
                                throw new CustomSqlException(111, "מאגר תער בקופת חולים כללית אינו זמין " + sqlEx.Message);
                            }
                        }
                    }

                    Cmd.CommandType = CommandType.Text;
                    Cmd.CommandText = @"select Mosad,MosadName from Tbl_Mosadot  where Mosad=@MosadDemogCode";
                    Cmd.Connection = connection;
                    Cmd.Parameters.AddWithValue("@MosadDemogCode", requestJson.MosadDemogCode);

                    try
                    {
                        using (SqlDataReader reader1 = Cmd.ExecuteReader())
                        {
                            if (!reader1.HasRows)
                            {
                                throw new CustomSqlException(105, "No records found for the given MosadDemogCode.");
                            }
                            if (reader1.Read())
                            {
                                MosadDemogCodeConverted = Convert.ToInt32(reader1["Mosad"]);
                                MosadName = reader1["MosadName"].ToString();
                                reader1.Close();
                                Cmd.Parameters.Clear(); // Clear previous parameters
                            }
                        }
                    }
                    catch (SqlException sqlEx) // Timeout error code
                    {
                        if (sqlEx.Number == -2)
                        {
                            throw new CustomSqlException(111, "מאגר תער בקופת חולים כללית אינו זמין " + sqlEx.Message);
                        }
                    }
                    Cmd.Parameters.Clear();

                    foreach (var profession in requestJson.Profession)
                    {
                        // Extract MiktzoaDesc from fileTypeDescMap
                        string miktzoaDesc = fileTypeDescMap.ContainsKey(profession.FileType) ? fileTypeDescMap[profession.FileType] : "";

                        // Extract MiktzoaCode from miktzoaCodes list
                        int miktzoaCode = profession.FileType;

                        // Get Rownumfiletype from the current profession
                        string checkQuery = @"
    SELECT COUNT(*)
    FROM RequestsOnLineOrdersList
    WHERE TZnumber = @CheckTZnumber
        AND (',' + MiktzoaCode + ',' LIKE '%,' + CAST(@CheckMiktzoaCode AS NVARCHAR(255)) + ',%')
        AND CONVERT(VARCHAR, OrderDate, 120) LIKE @CheckOrderDate + '%'
        AND MosadDemogCode = @CheckMosadDemogCode
        AND CONVERT(VARCHAR, FromDate, 120) LIKE @CheckFromDate + '%'
        AND CONVERT(VARCHAR, ToDate, 120) LIKE @CheckToDate + '%'";

                        Cmd.Connection = connection;
                        Cmd.CommandType = CommandType.Text;
                        Cmd.CommandText = checkQuery;
                        Cmd.Parameters.AddWithValue("@CheckTZnumber", requestJson.TZnumber);
                        Cmd.Parameters.AddWithValue("@CheckMiktzoaCode", miktzoaCode.ToString());
                        Cmd.Parameters.AddWithValue("@CheckOrderDate", requestJson.OrderDate.ToString("yyyy-MM-dd"));
                        Cmd.Parameters.AddWithValue("@CheckMosadDemogCode", MosadDemogCodeConverted);
                        Cmd.Parameters.AddWithValue("@CheckFromDate", requestJson.FromDate.ToString("yyyy-MM-dd"));
                        Cmd.Parameters.AddWithValue("@CheckToDate", requestJson.ToDate.ToString("yyyy-MM-dd"));

                        try
                        {
                            int existingRecords = (int)Cmd.ExecuteScalar();
                            Cmd.Parameters.Clear();
                            if (existingRecords > 0)
                            {
                                throw new CustomSqlException(105, "שגיאה טכנית בקובץ שהזמנה זו שודרה דרכו - שם קובץ נקלט בעבר");
                            }
                        }
                        catch (SqlException sqlEx) // Timeout error code
                        {
                            if (sqlEx.Number == -2)
                            {
                                throw new CustomSqlException(111, "מאגר תער בקופת חולים כללית אינו זמין " + sqlEx.Message);
                            }
                        }

                        int rownumfiletype = profession.Rownumfiletype;

                        Cmd.CommandType = CommandType.StoredProcedure;
                        Cmd.CommandText = "SP_InsertInto_RequestsOnLineOrdersList_AndGetIdentityValue";
                        Cmd.Parameters.AddWithValue("@OnLineOrderyear", OnLineOrderyear);
                        Cmd.Parameters.AddWithValue("@RequesterGroup", requestJson.RequesterGroup);
                        Cmd.Parameters.AddWithValue("@IsMosad", (object)requestJson.IsMosad ?? DBNull.Value);
                        bool isKehila = requestJson.IsMosad.HasValue ? !requestJson.IsMosad.Value : false;
                        Cmd.Parameters.AddWithValue("@IsKehila", isKehila);
                        Cmd.Parameters.AddWithValue("@MosadDemogCode", MosadDemogCodeConverted);
                        Cmd.Parameters.AddWithValue("@MosadName", MosadName);
                        Cmd.Parameters.AddWithValue("@MiktzoaRowNumber", MiktzoaRowNumber);
                        Cmd.Parameters.AddWithValue("@MiktzoaDesc", miktzoaDesc);
                        Cmd.Parameters.AddWithValue("@MiktzoaCode", miktzoaCode);
                        Cmd.Parameters.AddWithValue("@Rownumfiletype", rownumfiletype);
                        Cmd.Parameters.AddWithValue("@TZnumber", (long)requestJson.TZnumber);
                        Cmd.Parameters.AddWithValue("@SifratBikoretClalit", requestJson.SifratBikoret);
                        Cmd.Parameters.AddWithValue("@LastName", requestJson.LastName);
                        Cmd.Parameters.AddWithValue("@FirstName", requestJson.FirstName);
                        Cmd.Parameters.AddWithValue("@OrderDate", requestJson.OrderDate);
                        Cmd.Parameters.AddWithValue("@FromDate", requestJson.FromDate);
                        Cmd.Parameters.AddWithValue("@ToDate", requestJson.ToDate);
                        Cmd.Parameters.AddWithValue("@Comments", requestJson.Comments);
                        Cmd.Parameters.AddWithValue("@SugFile", 0);
                        Cmd.Parameters.AddWithValue("@OnLineStatusCode", requestJson.StatusCode);
                        Cmd.Parameters.AddWithValue("@ReceivingDocumentsCode", requestJson.ReceivingDocumentsCode);
                        Cmd.Parameters.AddWithValue("@signature", requestJson.signature);
                        Cmd.Parameters.AddWithValue("@UrgentTaarifType", requestJson.UrgentTaarifType);
                        Cmd.Parameters.AddWithValue("@IsVasarStatus", false);
                        Cmd.Parameters.AddWithValue("@VasarErrorDesc", "");
                        Cmd.Parameters.AddWithValue("@OT_GUID", "");
                        Cmd.Parameters.AddWithValue("@OTFileName", "");
                        Cmd.Parameters.AddWithValue("@PDFFileName", "");

                        SqlParameter outputParam = new SqlParameter("@GeneratedIdentity", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        Cmd.Parameters.Add(outputParam);

                        try
                        {
                            Cmd.ExecuteNonQuery();
                            Cmd.Parameters.Clear();
                        }
                        catch (SqlException sqlEx)
                        {
                            if (sqlEx.Number == -2)
                            {
                                throw new CustomSqlException(111, "מאגר תער בקופת חולים כללית אינו זמין " + sqlEx.Message);
                            }
                            else
                            {
                                response.Error = new ErrorDetails
                                {
                                    ErrorCode = -1,
                                    ErrorDesc = "Unexpected error" + sqlEx.Message
                                };
                                return JsonConvert.SerializeObject(response);
                            }
                        }

                        int generatedIdentityValue = Convert.ToInt32(outputParam.Value);
                        response.OnLineOrderNumber = generatedIdentityValue;

                        Cmd.CommandType = CommandType.Text;
                        Cmd.CommandText = @"SELECT C.CityName, D.Street, D.House, D.ZipCode
                        FROM DemographyData D
                        JOIN Tbl_Cities C ON D.CityCode = C.CityCode
                        WHERE D.TZNumber = @TZnumber2;";
                        Cmd.Parameters.AddWithValue("@TZnumber2", requestJson.TZnumber);

                        try
                        {
                            using (SqlDataReader reader = Cmd.ExecuteReader())
                            {
                                addressInfo = "";

                                if (reader.Read())
                                {
                                    addressInfo = reader["CityName"] + ", " + reader["Street"] + " " + reader["House"] + ", " + reader["ZipCode"];
                                }

                                reader.Close();
                                Cmd.Parameters.Clear();

                                Cmd.CommandText = @"INSERT INTO OnLineImportOrdersLog
                                (OnLineOrderNumber, OnLineOrderyear, RequesterGroup, IsMosad, IsKehila, MosadDemogCode, MiktzoaCode, FullTZnumber,
                                 LastName, FirstName, OrderDate, FormType, GeneralComments, ErrorCode,
                                 ReceivingDocumentsCode, ErrorDesc, signature, Status, AddresssendingDocuments,OnlineJison)
                                VALUES
                                (@OnLineOrderNumber, @OnLineOrderyear, @RequesterGroup, @IsMosad, @IsKehila, @MosadDemogCode, @MiktzoaCode, @FullTZnumber,
                                 @LastName, @FirstName, @OrderDate, @FormType, @GeneralComments, @ErrorCode,
                                 @ReceivingDocumentsCode, @ErrorDesc, @signature, @Status, @AddresssendingDocuments,@OnlineJison)";

                                Cmd.Parameters.AddWithValue("@OnLineOrderNumber", generatedIdentityValue);
                                Cmd.Parameters.AddWithValue("@OnLineOrderyear", OnLineOrderyear);
                                Cmd.Parameters.AddWithValue("@RequesterGroup", requestJson.RequesterGroup);
                                Cmd.Parameters.AddWithValue("@IsMosad", requestJson.IsMosad);
                                Cmd.Parameters.AddWithValue("@IsKehila", isKehila);
                                Cmd.Parameters.AddWithValue("@MosadDemogCode", requestJson.MosadDemogCode);
                                Cmd.Parameters.AddWithValue("@MiktzoaCode", miktzoaCode);  
                                long fullTZnumber = long.Parse(requestJson.TZnumber.ToString() + requestJson.SifratBikoret.ToString());
                                Cmd.Parameters.AddWithValue("@FullTZnumber", fullTZnumber);
                                Cmd.Parameters.AddWithValue("@LastName", requestJson.LastName);
                                Cmd.Parameters.AddWithValue("@FirstName", requestJson.FirstName);
                                Cmd.Parameters.AddWithValue("@OrderDate", requestJson.OrderDate);
                                Cmd.Parameters.AddWithValue("@FormType", 10);
                                Cmd.Parameters.AddWithValue("@GeneralComments", requestJson.Comments);
                                Cmd.Parameters.AddWithValue("@ErrorCode", requestJson.ErrorCode);
                                Cmd.Parameters.AddWithValue("@ReceivingDocumentsCode", requestJson.ReceivingDocumentsCode);
                                Cmd.Parameters.AddWithValue("@ErrorDesc", "");
                                Cmd.Parameters.AddWithValue("@signature", requestJson.signature);
                                Cmd.Parameters.AddWithValue("@Status", 1);
                                Cmd.Parameters.AddWithValue("@AddresssendingDocuments", (object)addressInfo ?? DBNull.Value);
                                Cmd.Parameters.AddWithValue("@OnlineJison",jsonData);
                                Cmd.ExecuteNonQuery();
                                Cmd.Parameters.Clear();
                            }
                        }
                        catch (SqlException sqlEx)
                        {
                            if (sqlEx.Number == -2)
                            {
                                throw new CustomSqlException(111, "מאגר תער בקופת חולים כללית אינו זמין " + sqlEx.Message);
                            }
                        }
                    }
                }
                // If the data insertion is successful:
                response.Error.ErrorCode = 0;
                response.Error.ErrorDesc = "Success";
                return JsonConvert.SerializeObject(response);
            }
        }
        catch (CustomSqlException customSqlEx)
        {
            response.Error = new ErrorDetails
            {
                ErrorCode = customSqlEx.ErrorCode,
                ErrorDesc = customSqlEx.Message
            };

            return JsonConvert.SerializeObject(response);
        }
        catch (SqlException sqlEx)
        {
            int errorCode = sqlEx.Number;
            string errorDescription = "";

            switch (errorCode)
            {
                case 2:
                    errorDescription = "No records found for the given MosadDemogCode.";
                    break;
                case 1:
                    errorDescription = "A record with the same TZnumber, MiktzoaCode, and OrderDate already exists.";
                    break;
                default:
                    errorDescription = "Unexpected error";
                    break;
            }

            response.Error = new ErrorDetails
            {
                ErrorCode = errorCode,
                ErrorDesc = errorDescription
            };

            return JsonConvert.SerializeObject(response);
        }
        catch (Exception ex)
        {
            response.Error = new ErrorDetails
            {
                ErrorCode = -1,
                ErrorDesc = "Unexpected error" + ex.Message
            };

            return JsonConvert.SerializeObject(response);
        }
    }
}
