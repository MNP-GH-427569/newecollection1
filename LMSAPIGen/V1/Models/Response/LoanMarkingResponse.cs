using APIBaseClassLibrary.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class LoanMarkingResponse : BaseResponse
    {
        public List<LoanMarkingProperties> LoanList { get; set; }
    }
    public class LoanMarkingProperties
    {
        public string Req_ID { get; set; }
        public string Loan_id { get; set; }
        public string Application_id { get; set; }
        public string Customer_id { get; set; }
        public string Customer_name { get; set; }
        public int Repo_agency { get; set; }
        public int Repo_status { get; set; }
        public string Agency_Name { get; set; }
        public string Reason_ID { get; set; }
        public string Reason_description { get; set; }
        public string Repo_date { get; set; }
        public string Asset_id { get; set; }
        public string Asset_type { get; set; }
        public string Collateral_Subtype { get; set; }
        public string Asset_description { get; set; }
        public int Loan_marking_status { get; set; }
        public int external_flag { get; set; }
        public string employee_code { get; set; }
        public string employee_name { get; set; }
        public string DELINQUENT_REASONS { get; set; }
    }
}
