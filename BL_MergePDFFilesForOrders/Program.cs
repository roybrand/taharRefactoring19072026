using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BL_MergePDFFilesForOrders
{
    class Program
    {
        static void Main(string[] args)
        {
            PDFMerge obj = new PDFMerge();
            obj.RunPDFMergeProccess();
        }
    }
}
