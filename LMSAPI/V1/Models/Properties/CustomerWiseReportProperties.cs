using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPI.V1.Models.Properties
{
    public class CustomerWiseReportProperties
    {
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }

        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }

        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }

        [JsonProperty("BranchName")]
        public string BRANCH_NAME { get; set; }

        [JsonProperty("PrincipleBalance")]
        public decimal PRINCIPLE_BAL { get; set; }

        [JsonProperty("DebtorsBalance")]
        public decimal DEBTORS_BAL { get; set; }

        [JsonProperty("AccruedInterest")]
        public decimal ACCRUED_INT { get; set; }

        [JsonProperty("LoanDate")]
        public DateTime LOAN_DATE { get; set; }

        [JsonProperty("CustomerId")]
        public string CUSTOMER_ID { get; set; }

        [JsonProperty("TotalInterest")]
        public decimal TOTAL_INT { get; set; }

        [JsonProperty("OtherCharge")]
        public decimal OTHER_CHARGE { get; set; }

        [JsonProperty("SettleVal")]
        public decimal SETTLE_VAL { get; set; }

        [JsonProperty("DueNo")]
        public decimal DUE_NO { get; set; }

        [JsonProperty("TotalInstal")]
        public int TOTAL_INSTAL { get; set; }

        [JsonProperty("MaturityDt")]
        public DateTime MATURITY_DT { get; set; }

        [JsonProperty("DueFrom")]
        public int DUE_FROM { get; set; }

        [JsonProperty("DueTo")]
        public int DUE_TO { get; set; }


    }

    public class ChargeDtlProperties
    {
        [JsonProperty("applicationId")]
        public int Application_Id { get; set; }
        
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }

        [JsonProperty("sequenceId")]
        public int Sequence_Id { get; set; }

        [JsonProperty("chargeId")]
        public int Charge_Id { get; set; }

        [JsonProperty("chargename")]
        public string CHARGE_NAME { get; set; }

        [JsonProperty("chargetype")]
        public string CHARGE_TYPE { get; set; }

        [JsonProperty("chargeamount")]
        public decimal CHARGE_AMOUNT { get; set; }

        [JsonProperty("effectiveamount")]
        public decimal EFFECTIVE_AMOUNT { get; set; }

        [JsonProperty("taxamount")]
        public decimal TAX_AMOUNT { get; set; }

        [JsonProperty("netamount")]
        public decimal NET_AMOUNT { get; set; }

        [JsonProperty("Paiddt")]
        public DateTime PAID_DATE { get; set; }

        [JsonProperty("receivedamount")]
        public decimal RECEIVED_AMOUNT { get; set; }

        [JsonProperty("Schemebased")]
        public string SCHEME_BASED { get; set; }

        

    }
}
