using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class RepaymentScheduleProperties
    {
        [JsonProperty("InstallmentNo")]
        public int INSTALLMENT_NO { get; set; }
        [JsonProperty("DueDate")]
        public DateTime DUE_DATE { get; set; }      
        [JsonProperty("InstallmentAmount")]
        public decimal INSTALLMENT_AMOUNT { get; set; }
       
        [JsonProperty("PrincipalAmount")]
        public decimal PRINCIPAL_AMOUNT { get; set; }
        [JsonProperty("InterestAmount")]
        public decimal INTEREST_AMOUNT { get; set; }
        [JsonProperty("OpeningBalance")]
        public decimal OPENINGBALANCE { get; set; }
        [JsonProperty("ClosingBalance")]
        public decimal CLOSINGBALANCE { get; set; }
        [JsonProperty("InterestDetails")]
        public string INTERESTDETAILS { get; set; }

    }
}
