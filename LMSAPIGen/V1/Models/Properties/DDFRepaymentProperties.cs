using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class DDFRepaymentProperties
    {


        [JsonProperty("DISBURSEMNET_DATE")]
        public string DISBURSEMNET_DATE { get; set; }

        [JsonProperty("FIRST_DUE_DATE")]
        public string FIRST_DUE_DATE { get; set; }

        [JsonProperty("LAST_DUE_DATE")]
        public string LAST_DUE_DATE { get; set; }

        [JsonProperty("TENURE")]
        public int TENURE { get; set; }

        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }
    }

    public class GetDDFRepaymentScheduleProperties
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
    public class GetDDFgetAllLoanProperties
    {


        [JsonProperty("DISBURSEMNET_DATE")]
        public DateTime DISBURSEMNET_DATE { get; set; }

        [JsonProperty("FIRST_DUE_DATE")]
        public DateTime FIRST_DUE_DATE { get; set; }

        [JsonProperty("LAST_DUE_DATE")]
        public DateTime LAST_DUE_DATE { get; set; }

        [JsonProperty("TENURE")]
        public int TENURE { get; set; }

        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }

        [JsonProperty("INTEREST_RATE")]
        public decimal INTEREST_RATE { get; set; }
    }
    public class DDFExistingRepaymentProperties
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
    public class ddfparamsProperties
    {
        [JsonProperty("Loan_Id")]
        public string Loan_Id { get; set; }

        [JsonProperty("irr")]
        public decimal irr { get; set; }

    }
    public class ddfBulkUploadProperties
    {
        [JsonProperty("sl_no")]
        public int sl_no { get; set; }

        [JsonProperty("Loan_Id")]
        public string Loan_Id { get; set; }

        [JsonProperty("DISBURSEMNET_DATE")]
        public DateTime DISBURSEMNET_DATE { get; set; }

        [JsonProperty("FIRST_DUE_DATE")]
        public DateTime FIRST_DUE_DATE { get; set; }

        [JsonProperty("LAST_DUE_DATE")]
        public DateTime LAST_DUE_DATE { get; set; }


        [JsonProperty("irr")]
        public decimal irr { get; set; }

        [JsonProperty("TENURE")]
        public int TENURE { get; set; }

        [JsonProperty("LoanAmount")]
        public decimal LOANAMOUNT { get; set; }

        [JsonProperty("remarks")]

        public string remarks { get; set; }

        [JsonProperty("excel_id")]
        public int excel_id { get; set; }

        [JsonProperty("STATUS_ID")]
        public int STATUS_ID { get; set; }

        [JsonProperty("TRANSATION_DATE")]
        public DateTime TRANSATION_DATE { get; set; }
    }
    public class GetDDFdetailsProperties
    {
        [JsonProperty("Loan_Id")]
        public string Loan_Id { get; set; }

        public string loan_status { get; set; }
        public DateTime loan_date { get; set; }
        public DateTime cancellation_date { get; set; }
        public DateTime disbursemnet_date { get; set; }
        public int installment_no { get; set; }
        public DateTime due_date { get; set; }
        public decimal openingbalance { get; set; }
        public decimal installment_amount { get; set; }
        public decimal principal_amount { get; set; }
        public decimal interest_amount { get; set; }
        public decimal closingbalance { get; set; }
        public string interestdetails { get; set; }
        public string Billed_Flag { get; set; }
        public string Is_Billing_Stopped { get; set; }
        public string EMI_PEMI_Flag { get; set; }
        public string partner_name { get; set; }
    }
}

