using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class CustomerDetailsProperties
    {
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }
        [JsonProperty("Name")]
        public string NAME { get; set; }
        [JsonProperty("HouseName")]
        public string HOUSE_NAME { get; set; }      
        [JsonProperty("AddressLine2")]
        public string ADDRESS_LINE_2 { get; set; }
        [JsonProperty("AddressLine3")]
        public string ADDRESS_LINE_3 { get; set; }
        [JsonProperty("Pincode")]
        public string PINCODE { get; set; }
        [JsonProperty("LoanDate")]
        public DateTime LOAN_DATE { get; set; }
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }
        [JsonProperty("InterestRate")]
        public decimal INTEREST_RATE { get; set; }      
        [JsonProperty("Tenure")]
        public int TENURE { get; set; }
        [JsonProperty("State")]
        public string state_name { get; set; }
        [JsonProperty("District")]
        public string district_name { get; set; }
        [JsonProperty("Country")]
        public string country_name { get; set; }
        [JsonProperty("mobileno")]
        public string mobile_phone { get; set; }
        [JsonProperty("primaryphone")]
        public string primary_phone { get; set; }
        [JsonProperty("emailid")]
        public string primary_email_id { get; set; }


    }
    public class CustomerDtlsProperties
    {
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }
        [JsonProperty("CustName")]
        public string CUST_NAME { get; set; }
        [JsonProperty("ApprovedAmt")]
        public decimal APPROVED_AMT { get; set; }
        [JsonProperty("OutstandingAmt")]
        public decimal OUTSTANDING_AMT { get; set; }
        [JsonProperty("TopupAmt")]
        public decimal TOPUP_AMT { get; set; }
        [JsonProperty("EsignFlag")]
        public int ESIGN_FLAG { get; set; }
        [JsonProperty("SchemeDtls")]
        public string SCHEME_DTLS { get; set; }
    }
    public class SchemeDetailsProperties
    {
        [JsonProperty("ROI")]
        public decimal ROI { get; set; }
        [JsonProperty("Tenure")]
        public int TENURE { get; set; }
        [JsonProperty("CalculationType")]
        public int CALCULATION_TYPE { get; set; }
        [JsonProperty("ProcessingFee")]
        public decimal PROCESSING_FEE { get; set; }
        [JsonProperty("SchemeID")]
        public int SCHEME_ID { get; set; }
        [JsonProperty("SchemeName")]
        public string SCHEME_NAME { get; set; }
    }
}
