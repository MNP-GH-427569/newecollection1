using APIBaseClassLibrary.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class SearchLoanResponse : BaseResponse
    {
        public string Loan_id { get; set; }
        public string Customer_id { get; set; }
        public string Customer_name { get; set; }
        public string loan_date { get; set; }
        public string loan_amount { get; set; }
        public List<LoanIDProperties> LoanList { get; set; }
    }
    public class LoanIDProperties
    {
        public string Loan_id { get; set; }
        public string loan_date { get; set; }
        public string loan_amount { get; set; }
    }
    public class GetTaxGstResponse :BaseResponse
    {
        public decimal GstAmount { get; set; }
        public decimal cessAmount { get; set; }
        public decimal TaxableAmount { get; set; }

    }
}
