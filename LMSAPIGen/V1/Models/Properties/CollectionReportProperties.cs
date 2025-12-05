using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class CollectionReportProperties
    {
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("BranchName")]
        public string BRANCH_NAME { get; set; }
        [JsonProperty("CollectionID")]
        public int COLLECTION_ID { get; set; }
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }
        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }      
        [JsonProperty("ReceiptDate")]
        public DateTime RECEIPT_DATE { get; set; }
        [JsonProperty("CollectionAmount")]
        public decimal COLLECTION_AMOUNT { get; set; }
        [JsonProperty("ReceiptNumber")]
        public string RECEIPT_NUMBER { get; set; }
        [JsonProperty("PaymentMode")]
        public String PAYMENT_MODE { get; set; }
        [JsonProperty("ProductName")]
        public String PRODUCT_NAME { get; set; }
        [JsonProperty("ProductCode")]
        public string PRODUCT_CODE { get; set; }      
        [JsonProperty("CollectedBy")]
        public string COLLECTED_BY { get; set; }

        [JsonProperty("Description")]
        public string DESCRIPTION { get; set; }
    }
}
