using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Properties
{
    public class GoldbackProperties
    {
        public string Loan_Id { get; set; }
        public string CUSTOMER_ID { get; set; }

        public string CUSTOMER_NAME { get; set; }

        public string LOAN_DATE { get; set; }
        public string LOAN_AMOUNT { get; set; }


        public string NO_OF_INSTALLMENTS_PAID { get; set; }
        public string CURRENT_DUE { get; set; }
        public string Duedate { get; set; }
        public string REPAYMENT_FREQUENCY { get; set; }
        public string INSTALLMENT_AMOUNT { get; set; }
        public string PRODUCT_NAME { get; set; }
        public string SCHEME_NAME { get; set; }
        public string MMR_AMOUNT { get; set; }
        public string emi_type { get; set; }

    }


    public class GoldTracterRepaymentProperties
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
