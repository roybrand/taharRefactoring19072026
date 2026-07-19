using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Text;
using System.Text.RegularExpressions;
using System.Drawing;
using System.Xml;
using System.IO;

/// <summary>
/// Summary description for Utils
/// </summary>
public static class Utils
{
    public static bool IsNumeric(string stringValue)
    {
        Regex _isNumber = new Regex(@"^\d+$");
        Match m = _isNumber.Match(stringValue);
        return m.Success;
    } // IsNumeric
    public static bool isInteger(string stringValue)
    {
        try
        {
            int test=int.Parse(stringValue);
        }
        catch
        {
            return false;
        }
        return true;
    }
    public static bool isLong(string stringValue)
    {
        try
        {
            long test = long.Parse(stringValue);
        }
        catch
        {
            return false;
        }
        return true;
    }
    public static bool IsDecimal(string s)
    {
        bool result;

        result = true;

        try
        {
            Decimal.Parse(s);
        }
        catch
        {
            result = false;
        }

        return result;
    }
    public static bool IsDate(string s)
    {
        bool result;

        result = true;

        try
        {
            DateTime.Parse(s);
        }
        catch
        {
            result = false;
        }

        return result;
    }
    public static bool IsValidEmailAddress(string sEmail)
    {
        if (sEmail == null)
        {
            return false;
        }

        int nFirstAT = sEmail.IndexOf('@');
        int nLastAT = sEmail.LastIndexOf('@');

        if ((nFirstAT > 0) && (nLastAT == nFirstAT) &&
            (nFirstAT < (sEmail.Length - 1)))
        {
            // address is ok regarding the single @ sign
            return (Regex.IsMatch(sEmail, @"(\w+)@(\w+)\.(\w+)"));
        }
        else
        {
            return false;
        }
    }

    public static decimal CalculatePatientAge(string DeathDate,string BirthDate)
    {
        DateTime chkBirthDate;
        DateTime.TryParse(BirthDate, out chkBirthDate);
        if (chkBirthDate > DateTime.Parse("01/01/1900"))
        {
            System.TimeSpan diffResult;
            if (DateTime.Parse(DeathDate).CompareTo(DateTime.Parse("01/01/1900")) > 0 )
            {
                diffResult = DateTime.Parse(DeathDate).Subtract(DateTime.Parse(BirthDate));
            }
            else
                diffResult = DateTime.Today.Subtract(DateTime.Parse(BirthDate));
            int WholeYears = diffResult.Days / 365;
            int AgeMonthes = diffResult.Days % 365 / 30;  // get not whole year monthes for age at request
            return decimal.Parse(WholeYears.ToString() + "." + AgeMonthes.ToString());
        }
        else
            return 0;
        
    }
    public static string BuildDate(string SourceDate)
    {
        string ReceiveDate = SourceDate.Replace("/", "").Replace("-", "").Replace(".", "").Trim();
        string YearPrefix = DateTime.Today.Year.ToString().Substring(0, 2);
        try
        {
            if (ReceiveDate.Length == 6) //short date 
            {
                ReceiveDate = ReceiveDate.Substring(0, 2) + "/" + ReceiveDate.Substring(2, 2) + "/" + YearPrefix + ReceiveDate.Substring(4, 2);
            }
            else if (ReceiveDate.Length > 6)
            {
                ReceiveDate = ReceiveDate.Substring(0, 2) + "/" + ReceiveDate.Substring(2, 2) + "/" + ReceiveDate.Substring(4, 4);
            }
        }
        catch
        {
            ReceiveDate = "";
        }
        return ReceiveDate;
    }
    public static string BuildTime(string SourceTime)
    {
        string ReceiveTime = SourceTime.Replace("/", "").Replace("-", "").Replace(".","").Replace(":","").Trim();
        switch (ReceiveTime.Length)
        {
            case 1: ReceiveTime="0"+ReceiveTime+":00"; break;
            case 2: ReceiveTime=ReceiveTime+":00";  break;
            case 3: ReceiveTime = "0" + ReceiveTime.Substring(0, 1) + ":" + ReceiveTime.Substring(1, 2); break; 
            case 4: ReceiveTime=ReceiveTime.Substring(0,2)+":"+ReceiveTime.Substring(2,2); break;
            default : ReceiveTime="";break;
        }
        return ReceiveTime;
    }
   
    #region "replaceDangerousXMLCharacters"
    public static string replaceDangerousXMLCharacters(string sIn) 
    {
        string sRet  = sIn;
       
        sRet = sRet.Replace("<", "&lt;");
        sRet = sRet.Replace(">", "&gt;");
        sRet = sRet.Replace("\"", "&quot;");
        return sRet;
    }

    public static string restoreDangerousXMLCharacters(string sIn) 
    {
         string sRet  = sIn;
        sRet = sRet.Replace("&lt;", "<");
        sRet = sRet.Replace("&gt;", ">");
         sRet = sRet.Replace("&quot;", "\"");

         return sRet;
    }
#endregion


    public static string GetXmlString(string strFile)
    {
        // Load the xml file into XmlDocument object.
        XmlDocument xmlDoc = new XmlDocument();
        try
        {
            xmlDoc.Load(strFile);
        }
        catch
        {

        }
        // Now create StringWriter object to get data from xml document.
        StringWriter sw = new StringWriter();
        XmlTextWriter xw = new XmlTextWriter(sw);
        xmlDoc.WriteTo(xw);
        return sw.ToString();
    }

    public static string Base64Encoding(string MessageBody)
    {
            
        byte[] encData_byte = new byte[MessageBody.Length];
        encData_byte = System.Text.Encoding.UTF8.GetBytes(MessageBody);
        return Convert.ToBase64String(encData_byte);

    }

    public static string Base64Decoding(string encodedBodyData)
    {

        System.Text.UTF8Encoding encoder = new System.Text.UTF8Encoding();
        System.Text.Decoder utf8Decode = encoder.GetDecoder();

        byte[] todecode_byte = Convert.FromBase64String(encodedBodyData);
        int charCount = utf8Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length);
        char[] decoded_char = new char[charCount];
        utf8Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0);

        return new String(decoded_char);
    }   

       public static string StrToken(string context, char delimiter, int count)
    {
        string[] Context = context.Split(delimiter);
        if (count > Context.Length)
            return null;
        return Context[count];
    }

    public static int StrTokenIdx(string context, string token, char delimiter)
    {
        string[] Context = context.Split(delimiter);
        for(int i=0; i<Context.Length; i++)
        {
            if(token.Equals(Context[i]))
                return i;
        }
        return -1;
    }

    public static int StrTokenCnt(string context, char delimiter)
    {
        string[] Context = context.Split(delimiter);
        return Context.Length;    
    }

    public static int CheckDigit(int num)
    {
        int digit, sum = 0;
        for (int i = 1; i <= 8; i++)
        {
            digit = num % 10;
            if (i % 2 != 0) digit *= 2;
            sum += digit % 10 + digit / 10;
            num = num / 10;
        }
        int checkdigit = (1 + sum / 10) * 10 - sum;
        checkdigit = checkdigit % 10;
        return checkdigit;
    }

    public static bool IsValidPhoneNo(string phoneNo)
    {
        //"^0(2|3|4|7|8|9|77|50|52|53|54|55|56|57|58|72|73|74|76|77|78)([-]{0,1})\\d{7}";        
        string RegExp = "^\\d{7}$";
            
        Match match = Regex.Match(phoneNo, RegExp,RegexOptions.IgnoreCase);
        return match.Success;
    }

    public static string CleanUsingWhiteList(string Pattern, string Value)
    {
        StringBuilder CleanValue = new StringBuilder(Value.Length);
        for (int i = 0; i < Value.Length; i++)
        {
            if (Pattern.IndexOf(Value[i]) != -1)
                CleanValue.Append(Value.Substring(i, 1));
        }
        return CleanValue.ToString();
    }    

    public static string ParseMessage(string MessageCode, string Parameters, DataTable MessagesTable)
    {
        string Message;
        DataRow tmpRow = MessagesTable.Select(MessageCode)[0];
        Message = tmpRow["MessageContent"].ToString();
        return Message;
    }
    public class PDFUploadEventArgs : EventArgs
    {
        public bool btnSaveEnable { get; set; }
        
    }
}