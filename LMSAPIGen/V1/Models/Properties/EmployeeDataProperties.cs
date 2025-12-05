using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class EmployeeDataProperties
    {
        
        [JsonProperty("EmployeeCode")]
        public string EMPLOYEE_CODE { get; set; }

      
        [JsonProperty("CustName")]
        public string CUST_NAME { get; set; }

        [JsonProperty("ProposalID")]
        public string PROPOSAL_ID { get; set; }


        [JsonProperty("Tenure")]
        public int TENURE { get; set; }

       
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }

     
    }   
}
