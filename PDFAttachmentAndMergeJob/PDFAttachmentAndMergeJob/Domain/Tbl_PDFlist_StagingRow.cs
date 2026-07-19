using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PDFAttachmentAndMergeJob.Domain
{
    public class Tbl_PDFlist_StagingRow
    {
        public long PDFRowID { get; set; }
        public string NewFileNameForVault { get; set; }
    }
}
