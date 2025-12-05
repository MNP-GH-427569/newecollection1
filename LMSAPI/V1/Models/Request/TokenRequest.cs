using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Request
{
    public class TokenRequest
    {
        public string employeeId { get; set; }
        public string branchID { get; set; }
        public string token { get; set; }
    }
}
