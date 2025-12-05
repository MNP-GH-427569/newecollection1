using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class CVLoginRequest
    {
            public string employeeId { get; set; }
            public string password { get; set; }
            public int branchID { get; set; }
            public string siganture { get; set; }
            public int productID { get; set; }
        }

        public class CVLoginBranchRequest
        {

            public int FirmID { get; set; }

            public string UserID { get; set; }

            public int ProductID { get; set; }
        }
    
}
