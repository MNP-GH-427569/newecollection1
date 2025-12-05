using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class HeadApprovalRequest
    {
        public string emp_code { get; set; }

        public string loan_id { get; set; }
    }
}
