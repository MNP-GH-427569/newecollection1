using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Request
{
    public class SRPostRequest
    {
        public string LoanId { get; set; }
        public string typeId { get; set; }
        public string UserID { get; set; }
        public string RequestData { get; set; }
    }
}
