using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class LoanLinkingRequest
    {
        public int FirmId { get; set; }
        public int ProductId { get; set; }
        public string LanLinking { get; set; }
        public int Flag { get; set; }
        public string userId { get; set; }
    }
    public class LoanDeLinkingRequest
    {
        public string secondaryLoanId { get; set; }
        public string primaryLoanId { get; set; }
        public int Flag { get; set; }
        public string userId { get; set; }
        public int FirmId { get; set; }
        public int ProductId { get; set; }
    }
    public class GetLoanLinkingRequest
    {
        public string loanId { get; set; }
    }
}
