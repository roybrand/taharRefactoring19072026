
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for OnlineRequestJson
/// </summary>
public class OnlineRequestWrapper
{
    public OnlineRequestJson Parameters { get; set; }
}

public class OnlineRequestJson
{
    public int RequesterGroup { get; set; }
    public bool? IsMosad { get; set; }
    public int MosadDemogCode { get; set; }
    public List<Profession> Profession { get; set; }
    public long TZnumber { get; set; }
    public int SifratBikoret { get; set; }
    public string LastName { get; set; }
    public string FirstName { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public string Comments { get; set; }
    public string SugFile { get; set; }
    public int StatusCode { get; set; }
    public int ErrorCode { get; set; }
    public int ReceivingDocumentsCode { get; set; }
    public int signature { get; set; }
    public int? UrgentTaarifType { get; set; }
    public int DeliveryTypeReceive { get; set; }
}

public class Profession
{
    public int FileType { get; set; }
    public int Rownumfiletype { get; set; }
}
