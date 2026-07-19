using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for CamilionDocDto
/// </summary>
public class CamilionDocDto
{
    public int DocumentID { get; set; }
    public int DocumentTypeID { get; set; }
    public DateTime EventDate { get; set; }
    public string DoctorFullName { get; set; }
    public CamilionDocDto()
    {
      
    }
}