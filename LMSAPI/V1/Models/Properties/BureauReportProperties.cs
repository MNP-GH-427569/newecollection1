using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPI.V1.Models.Properties
{
    public class BureauReportProperties
    {
        [JsonProperty("CONSUMERID")]
        public string CONSUMER_ID { get; set; }

        [JsonProperty("CONSUMERNAME")]
        public string CONSUMER_NAME { get; set; }

        [JsonProperty("DOB")]
        public string DOB { get; set; }

        [JsonProperty("GENDER")]
        public string GENDER { get; set; }

        [JsonProperty("INCOME_TAXID")]
        public string INCOME_TAXID { get; set; }

        [JsonProperty("PASSPORT_NO")]
        public string PASSPORT_NO { get; set; }

        [JsonProperty("PASSPORT_ISSUE_DATE")]
        public string PASSPORT_ISSUE_DATE { get; set; }

        [JsonProperty("PASSPORT_EXPIRY_DATE")]
        public string PASSPORT_EXPIRY_DATE { get; set; }

        [JsonProperty("VOTER_ID")]
        public string VOTER_ID { get; set; }

        [JsonProperty("DRIVING_LICENSE_NO")]
        public string DRIVING_LICENSE_NO { get; set; }

        [JsonProperty("DRIVING_LICENSE_ISSUEDT")]
        public string DRIVING_LICENSE_ISSUEDT { get; set; }

        [JsonProperty("DRIVING_LICENSE_EXPDT")]
        public string DRIVING_LICENSE_EXPDT { get; set; }

        [JsonProperty("RATIONCARD_NO")]
        public string RATIONCARD_NO { get; set; }

        [JsonProperty("UNIVERSAL_ID")]
        public string UNIVERSAL_ID { get; set; }

        [JsonProperty("ADDITIONAL_ID1")]
        public string ADDITIONAL_ID1 { get; set; }

        [JsonProperty("ADDITIONAL_ID2")]
        public string ADDITIONAL_ID2 { get; set; }

        [JsonProperty("PHNO_MOBILE")]
        public string PHNO_MOBILE { get; set; }

        [JsonProperty("PHNO_RESIDENCE")]
        public string PHNO_RESIDENCE { get; set; }

        [JsonProperty("PHNO_OFFICE")]
        public string PHNO_OFFICE { get; set; }

        [JsonProperty("EXTENSION_OFFICE")]
        public string EXTENSION_OFFICE { get; set; }

        [JsonProperty("PHNO_OTHER")]
        public string PHNO_OTHER { get; set; }

        [JsonProperty("EXTENSION_OTHER")]
        public string EXTENSION_OTHER { get; set; }

        [JsonProperty("MAIL_ID1")]
        public string MAIL_ID1 { get; set; }

        [JsonProperty("MAIL_ID2")]
        public string MAIL_ID2 { get; set; }

        [JsonProperty("ADDRESS1")]
        public string ADDRESS1 { get; set; }

        [JsonProperty("STATE_CODE1")]
        public string STATE_CODE1 { get; set; }

        [JsonProperty("state_name")]
        public string state_name { get; set; }

        [JsonProperty("PIN_CODE1")]
        public string PIN_CODE1 { get; set; }

        [JsonProperty("ADDRESS_CATEGORY1")]
        public string ADDRESS_CATEGORY1 { get; set; }

        [JsonProperty("Address_type_Descr")]
        public string Address_type_Descr { get; set; }

        [JsonProperty("RESIDENCE_CODE1")]
        public string RESIDENCE_CODE1 { get; set; }

        [JsonProperty("ADDRESS2")]
        public string ADDRESS2 { get; set; }

        [JsonProperty("STATE_CODE2")]
        public string STATE_CODE2 { get; set; }

        [JsonProperty("statename2")]
        public string statename2 { get; set; }

        [JsonProperty("PIN_CODE2")]
        public string PIN_CODE2 { get; set; }

        [JsonProperty("ADDRESS_CATEGORY2")]
        public string ADDRESS_CATEGORY2 { get; set; }

        [JsonProperty("address_category2")]
        public string address_category2 { get; set; }

        [JsonProperty("RESIDENCE_CODE2")]
        public string RESIDENCE_CODE2 { get; set; }

        [JsonProperty("CURRENTNEW_MEMBER_CODE")]
        public string CURRENTNEW_MEMBER_CODE { get; set; }

        [JsonProperty("CURRENTNEW_MEMBER_NAME")]
        public string CURRENTNEW_MEMBER_NAME { get; set; }

        [JsonProperty("CURRENTNEW_ACCNO")]
        public string CURRENTNEW_ACCNO { get; set; }

        [JsonProperty("ACCOUNT_TYPE")]
        public string ACCOUNT_TYPE { get; set; }

        [JsonProperty("bank_account_type")]
        public string bank_account_type { get; set; }

        [JsonProperty("OWNERSHIP_INDICATOR")]
        public string OWNERSHIP_INDICATOR { get; set; }

        [JsonProperty("TYPE")]
        public string TYPE { get; set; }

        [JsonProperty("AGREEMENT_NO")]
        public string AGREEMENT_NO { get; set; }

        [JsonProperty("PRODUCT")]
        public string PRODUCT { get; set; }

        [JsonProperty("SCHEME_DESCRIPTION")]
        public string SCHEME_DESCRIPTION { get; set; }

        [JsonProperty("PROMOTION_DESCRIPTION")]
        public string PROMOTION_DESCRIPTION { get; set; }

        [JsonProperty("BRANCH_ID")]
        public string BRANCH_ID { get; set; }

        [JsonProperty("BRANCH_NAME")]
        public string BRANCH_NAME { get; set; }

        [JsonProperty("APPLICATION_ID")]
        public string APPLICATION_ID { get; set; }

        [JsonProperty("DISBURSAL_DATE")]
        public string DISBURSAL_DATE { get; set; }

        [JsonProperty("AMOUNT_DISBURSED")]
        public string AMOUNT_DISBURSED { get; set; }

        [JsonProperty("BAL_PRIN_INT_OVERDUE")]
        public string BAL_PRIN_INT_OVERDUE { get; set; }

        [JsonProperty("BALANCE_PRINCIPAL")]
        public string BALANCE_PRINCIPAL { get; set; }

        [JsonProperty("EMI_AMOUNT")]
        public string EMI_AMOUNT { get; set; }

        [JsonProperty("DPD")]
        public string DPD { get; set; }

        [JsonProperty("PRINCIPAL_OVERDUE")]
        public string PRINCIPAL_OVERDUE { get; set; }

        [JsonProperty("INTEREST_OVERDUE")]
        public string INTEREST_OVERDUE { get; set; }

        [JsonProperty("EMI_OVERDUE")]
        public string EMI_OVERDUE { get; set; }

        [JsonProperty("OTHER_OVERDUE")]
        public string OTHER_OVERDUE { get; set; }

        [JsonProperty("TOTAL_OVERDUE")]
        public string TOTAL_OVERDUE { get; set; }

        [JsonProperty("PEMI_OVERDUE")]
        public string PEMI_OVERDUE { get; set; }

        [JsonProperty("PRINCIPAL_RECEIVED")]
        public string PRINCIPAL_RECEIVED { get; set; }

        [JsonProperty("ACCRUED_INTEREST")]
        public string ACCRUED_INTEREST { get; set; }

        [JsonProperty("UNADJUSTED_AMOUNT")]
        public string UNADJUSTED_AMOUNT { get; set; }

        [JsonProperty("LOAN_STATUS")]
        public string LOAN_STATUS { get; set; }

        [JsonProperty("CURRENCY_CODE")]
        public string CURRENCY_CODE { get; set; }

        [JsonProperty("DUEDAY")]
        public string DUEDAY { get; set; }

        [JsonProperty("UNREALIZED_AMOUNT")]
        public string UNREALIZED_AMOUNT { get; set; }

        [JsonProperty("OVERDUE_CHQ_BOUNCED_CHG")]
        public string OVERDUE_CHQ_BOUNCED_CHG { get; set; }

        [JsonProperty("OVERDUE_LPI_CHARGES")]
        public string OVERDUE_LPI_CHARGES { get; set; }

        [JsonProperty("OVERDUE_DATE")]
        public string OVERDUE_DATE { get; set; }

        

       

       

       

       
                                                     
    }
}
