using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class LoandetailsReportResponse : BaseResponse
    {
        public List<LoandetailsReportProperties> loandetailsList { get; set; }
    }
    public class SettlementDetailsResponse : BaseResponse
    {
        public string CustomerName { get; set; }

        public string CustomerAddress { get; set; }

        public string Locality { get; set; }

        public string State { get; set; }

        public decimal LoanAmount { get; set; }

        public string LoanDate { get; set; }

        public decimal FuturePrinciple { get; set; }

        public decimal CurrentDue { get; set; }

        public decimal LateFee { get; set; }

        public decimal ChargesPending { get; set; }

        public decimal SettlementValue { get; set; }
        public List<settleProperties> settlementList { get; set; }
    }
    public class DealerLoanDataResponse : BaseResponse
    {
        public List<DealerLoanDataProperties> dealerloanList { get; set; }
    }

}
