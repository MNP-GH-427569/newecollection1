using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPI.V1.Models.Properties
{
    public class OverdueExtractProperties
    {
        [JsonProperty("OverdueDate")]
        public DateTime OVERDUE_DATE { get; set; }
        [JsonProperty("Product")]
        public string PRODUCT { get; set; }
        [JsonProperty("Scheme")]
        public string SCHEME { get; set; }
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("BranchName")]
        public string BRANCH_NAME { get; set; }
        [JsonProperty("ApplicationID")]
        public int APPLICATION_ID { get; set; }
        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }
        [JsonProperty("CustomerID")]
        public string CUSTOMER_ID { get; set; }
        [JsonProperty("DisbAmt")]
        public decimal DISBURSED_AMOUNT { get; set; }
        [JsonProperty("DisbDate")]
        public DateTime DISBURSED_DATE { get; set; }
        [JsonProperty("BalPrinIntOverdue")]
        public decimal BAL_PRIN_INT_OVERDUE { get; set; }
        [JsonProperty("BalancePrincipal")]
        public decimal BALANCE_PRINCIPAL { get; set; }
        [JsonProperty("EMIAmount")]
        public decimal EMI_AMOUNT { get; set; }
        [JsonProperty("DPD")]
        public int DPD { get; set; }
        [JsonProperty("EmiOverdie")]
        public decimal EMI_OVERDUE { get; set; }
        [JsonProperty("TotalOverdue")]
        public decimal TOTAL_OVERDUE { get; set; }
     
       
    }

    public class LoanOverdueProperties
    {
        [JsonProperty("OverdueDate")]
        public DateTime OVERDUE_DATE { get; set; }
        [JsonProperty("AgreementNo")]
        public string AGREEMENTNO { get; set; }
        [JsonProperty("ProductId")]
        public int PRODUCTID { get; set; }
        [JsonProperty("Product")]
        public string PRODUCT { get; set; }        
        [JsonProperty("SchemeDescription")]
        public string SCHEME_DESCRIPTION { get; set; }
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("BranchName")]
        public string BRANCH_NAME { get; set; }
        [JsonProperty("ApplicationID")]
        public int APPLICATION_ID { get; set; }
        [JsonProperty("ApplicationNumber")]
        public string APPLICATION_NUMBER { get; set; }
        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }
        [JsonProperty("CustomerID")]
        public string CUSTOMER_ID { get; set; }
        [JsonProperty("DisbDate")]
        public DateTime DISBURSAL_DATE { get; set; }
        [JsonProperty("DisbAmt")]
        public decimal AMOUNT_DISBURSED { get; set; }
        [JsonProperty("BalPrinIntOverdue")]
        public decimal BALPRIN_INTOVERDUE { get; set; }
        [JsonProperty("BalancePrincipal")]
        public decimal BALANCE_PRINCIPAL { get; set; }
        [JsonProperty("EMIAmount")]
        public decimal EMI_AMOUNT { get; set; }
        [JsonProperty("DPD")]
        public int DPD { get; set; }
        [JsonProperty("OverdueEMIPrinciple")]
        public decimal OVERDUEEMIPRINCIPAL { get; set; }
        [JsonProperty("OverdueEMIInterest")]
        public decimal OVERDUEEMIINTEREST { get; set; }
        [JsonProperty("EmiOverdie")]
        public decimal EMI_OVERDUE { get; set; }
        [JsonProperty("OverdueOtherCharges")]
        public decimal OVERDUE_OTHERCHARGES { get; set; }
        [JsonProperty("TotalOverdue")]
        public decimal TOTAL_OVERDUE { get; set; }
        [JsonProperty("PEMIOverdue")]
        public decimal PEMI_OVERDUE { get; set; }
        [JsonProperty("OverdueChequeBounced")]
        public decimal OVERDUECHEQUEBOUNCED { get; set; }
        [JsonProperty("OverdueLPICharges")]
        public decimal OVERDUELPICHARGES { get; set; }
        [JsonProperty("Principal_Received")]
        public decimal PRINCIPAL_RECEIVED { get; set; }
        [JsonProperty("Accrued_Interest")]
        public decimal ACCRUED_INTEREST { get; set; }
        [JsonProperty("Unadjusted_Amount")]
        public decimal UNADJUSTED_AMOUNT { get; set; }
        [JsonProperty("Loan_Status")]
        public string LOAN_STATUS { get; set; }
        [JsonProperty("DueDay")]
        public decimal Due_Day { get; set; }



    }
}
