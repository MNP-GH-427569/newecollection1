using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class AddLoanMarkingRequest
    {
        public string Loan_ID { get; set; }
        public string Customer_ID { get; set; }
        public string Asset_ID { get; set; }
        public int Repo_Agency_ID { get; set; }
        public int Reason_ID { get; set; }
        public int Status { get; set; }
        public string Reason { get; set; }
        public string Repo_Date { get; set; }
        public string Enter_By { get; set; }
        public int External_Status { get; set; }
        public string Employee_code { get; set; }
        public string Employee_Name { get; set; } 
        public string DELINQUENT_REASONS { get; set; }
    }
    public class LoanMarkingApprovalRequest
    {
        public string Req_ID { get; set; }
        public string Loan_ID { get; set; }
        public string Repo_Status { get; set; }
        public string Enter_By { get; set; }
        public int Status { get; set; }
    }
}
