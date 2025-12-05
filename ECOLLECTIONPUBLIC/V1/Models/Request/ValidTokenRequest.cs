using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ECOLLECTIONPUBLIC.Models.Request
{
    public class TokenRequest
    {
        public string userContextObj { get; set; }

        public string employeeId { get; set; }
        public string branchID { get; set; }
        public string token { get; set; }
    }
}
