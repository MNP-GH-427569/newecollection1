using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPI.V1.Models.Properties
{
    public class DocumentProperties
    {
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [JsonProperty("DocumentName")]
        public string DOCUMENT_NAME { get; set; }

        [JsonProperty("DocumentDescription")]
        public string DOCUMENT_DESCRIPTION { get; set; }

        [JsonProperty("DocumentClassID")]
        public int DOCUMENT_CLASSIFICATION_ID { get; set; }

        [JsonProperty("DocumentTypeID")]
        public int DOCUMENT_TYPE_ID { get; set; }

        [JsonProperty("IsValidityRequired")]
        public int IS_VALIDITY_REQUIRED { get; set; }


        [JsonProperty("IsVerificationRequired")]
        public int IS_VERIFICATION_REQUIRED { get; set; }


        [JsonProperty("IsScannedCopy")]
        public int IS_SCANNED_COPY { get; set; }

        [JsonProperty("IsOriginal")]
        public int IS_ORIGINAL { get; set; }

        [JsonProperty("WarningDays")]
        public int WARNING_DAYS { get; set; }

        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }


        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [JsonProperty("DocumentID")]
        public int DOCUMENT_ID { get; set; }
   

        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }




        [JsonProperty("IsPOA")]
        public string is_poa { get; set; }
        [JsonProperty("IsPOI")]
        public string is_poi { get; set; }
        [JsonProperty("IsOthers")]
        public string is_others { get; set; }


    }
    public class DocumentCategoryProperties
    {
        [JsonProperty("CategoryID")]
        public int Category_ID { get; set; }

        [JsonProperty("CategoryName")]
        public string Category_Name { get; set; }

        [JsonProperty("CategoryType")]
        public int Category_Type { get; set; }

    }
    public class CategoryFunctionProperties
    {
        [JsonProperty("FunctionID")]
        public int FUNCTION_ID { get; set; }

        [JsonProperty("FunctionName")]
        public string FUNCTION_NAME { get; set; }

       

    }
    public class CategoryDocumentProperties
    {
        [JsonProperty("DocumentID")]
        public int DOCUMENT_ID { get; set; }

        [JsonProperty("DocumentName")]
        public string DOCUMENT_NAME { get; set; }
        
        [JsonProperty("IsRequired")]
        public int IsRequired { get; set; }

        [JsonProperty("Days")]
        public int Days { get; set; }
    }
    public class DocumentCheckProperties
    {
      

        [JsonProperty("Msg")]
        public string Msg { get; set; }

      
        [JsonProperty("StatusId")]
        public int StatusId { get; set; }
    }
    public class PDDocumentProperties
    {
        [JsonProperty("LoanId")]
        public string LOAN_ID { get; set; }

        [JsonProperty("DocumentID")]
        public int DOCUMENT_ID { get; set; }

        [JsonProperty("DocumentName")]
        public string DOCUMENT_NAME { get; set; }

        [JsonProperty("IsRequired")]
        public int Is_Required { get; set; }
    }
    public class PDDocumentReportProperties
    {
        [JsonProperty("LoanId")]
        public string LOAN_ID { get; set; }

        [JsonProperty("DocumentID")]
        public int DOCUMENT_ID { get; set; }

        [JsonProperty("DocumentName")]
        public string DOCUMENT_NAME { get; set; }

       
    }
}
