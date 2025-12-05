using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class GSTCalcRequest
    {
        public int chargeID { get; set; }
        public string loanID { get; set; }
        public int type { get; set; }
        public decimal Amount { get; set; }
    }
}
