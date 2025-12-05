using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class TerminationRequest
    {
        public int flag { get; set; }
        public string loanId { get; set; }
        public int productId { get; set; }
        public int firmId { get; set; }
        public int branchId { get; set; }
        public string ttransDate { get; set; }
        public string ftransDate { get; set; }
             
    }
}
