using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Properties
{
    public class DealerApprovalDocProperties
    {
        public int dealerID { get; set; }
        public int document_no { get; set; }
        public int document_type { get; set; }
        public string remarks { get; set; }
        public int status { get; set; }
    }
}
