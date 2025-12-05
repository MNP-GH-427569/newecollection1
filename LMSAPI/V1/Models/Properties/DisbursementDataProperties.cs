using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPI.V1.Models.Properties
{
    public class DisbursementDataProperties
    {
        [JsonProperty("CustomerID")]
        public string CUSTOMER_ID { get; set; }
        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }         
        [JsonProperty("Tenure")]
        public int TENURE { get; set; }
        [JsonProperty("InterestRate")]
        public decimal INTEREST_RATE { get; set; }
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }
        [JsonProperty("LoanDate")]
        public string LOAN_DATE { get; set; }
        [JsonProperty("BranchName")]
        public string BRANCH_NAME { get; set; }
        [JsonProperty("MobilePhone")]
        public string MOBILE_PHONE { get; set; }

    }
    public class DivisionList
    {
        [JsonProperty("divisionId")]
        public int Division_Id { get; set; }
        [JsonProperty("division")]
        public string Division_Name { get; set; }
    }
}
