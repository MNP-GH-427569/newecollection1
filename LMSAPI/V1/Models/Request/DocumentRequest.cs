using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;
namespace LMSAPI.V1.Models.Request
{
    public class DocumentRequest
    {


        #region Declaration
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = "Document Name is required")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid document name")]
        [JsonProperty("DocumentName")]
        public string DOCUMENT_NAME { get; set; }

        [Required(ErrorMessage = "Document description is required")]
        [StringLength(100, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid document description")]
        [JsonProperty("DocumentDescription")]
        public string DOCUMENT_DESCRIPTION { get; set; }


        [Required(ErrorMessage = "Document classification id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid document classification id")]
        [JsonProperty("DocumentClassID")]
        public int DOCUMENT_CLASSIFICATION_ID { get; set; }

        [Required(ErrorMessage = "Document type id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid document type id")]
        [JsonProperty("DocumentTypeID")]
        public int DOCUMENT_TYPE_ID { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "please use valid warning days")]
        [JsonProperty("WarningDays")]
        public int WARNING_DAYS { get; set; }


        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "please use valid validity required or not")]
        [JsonProperty("IsValidityRequired")]
        public int IS_VALIDITY_REQUIRED { get; set; }


        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "please use valid verification required or not")]
        [JsonProperty("IsVerificationRequired")]
        public int IS_VERIFICATION_REQUIRED { get; set; }


        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "please use valid scanned copy or not")]
        [JsonProperty("IsScannedCopy")]
        public int IS_SCANNED_COPY { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "please use valid original or not")]
        [JsonProperty("IsOriginal")]
        public int IS_ORIGINAL { get; set; }

        [Required(ErrorMessage = "Product ID is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid product id")]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid document id")]
        [JsonProperty("DocumentID")]
        public int DOCUMENT_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid document id")]
        [JsonProperty("ISPOA")]
        public int is_poa { get; set; }
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid document id")]
        [JsonProperty("ISPOI")]
        public int is_poi { get; set; }
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid document id")]
        [JsonProperty("ISOTHER")]
        public int is_other { get; set; }

      //  public List<DocumentDtl> DocDtl { get; set; }

        #endregion
    }
    public class DocumentDtl
    {
        [Required(ErrorMessage = "Document type id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid document type id")]
        [JsonProperty("DocumentTypeID")]
        public int DOCUMENT_TYPE_ID { get; set; }
    }

    public class DocumentFunctionRequest
    {
        #region Declaration
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = "Product ID is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid product id")]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        [Required(ErrorMessage = "Category Name is required")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid category name")]
        [JsonProperty("CategoryName")]
        public string CATEGORY_NAME { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }       

        public List<CategoryFunctionDetailsRequest> CATEGORY_FUNCTION_DETAILS { get; set; }
        public List<FunctionDocumentDetailsRequest> FUNCTION_DOCUMENT_DETAILS { get; set; }
        public int CATEGORY_TYPE_ID { get; set; }



        #endregion
    }
    public class DocumentUpdateRequest
    {
        #region Declaration
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = "Product ID is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid product id")]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        [Required(ErrorMessage = "Category Name is required")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid category name")]
        [JsonProperty("CategoryName")]
        public string CATEGORY_NAME { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }

        public List<CategoryFunctionDetailsRequest> CATEGORY_FUNCTION_DETAILS { get; set; }
        public List<FunctionDocumentDetailsRequest> FUNCTION_DOCUMENT_DETAILS { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid category id")]
        [JsonProperty("CategoryID")]
        public int Category_ID { get; set; }

        #endregion
    }

    public class CategoryFunctionDetailsRequest
    {
        [Required(ErrorMessage = "Function ID is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid function id")]
        [JsonProperty("FunctionID")]
        public int Function_ID { get; set; }


    }
    public class FunctionDocumentDetailsRequest
    {

        [Required(ErrorMessage = "Document ID is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid document id")]
        [JsonProperty("DocumentID")]
        public int Document_ID { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "please use valid isrequired or not")]
        [JsonProperty("IsRequired")]
        public int IS_REQUIRED { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "please use valid due days")]
        [JsonProperty("DueDays")]
        public int Due_DAYS { get; set; }
    }
    public class DocumentCategoryRequest
    {
        [Required(ErrorMessage = "Category ID is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid category id")]
        [JsonProperty("CategoryID")]
        public int Category_ID { get; set; }

        public int product_id { get; set; }
    }

    public class DocumentCategoryCheckRequest
    {
        [Required(ErrorMessage = "Function ID is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid function id")]
        [JsonProperty("FunctionID")]
        public int Function_ID { get; set; }

        [Required(ErrorMessage = "Application ID is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid application id")]
        [JsonProperty("ApplicationID")]
        public int APPLICATION_ID { get; set; }

        [Required(ErrorMessage = "Flag ID is required")]
        [JsonProperty("FlagID")]
        public string FLAG_ID { get; set; }
    }

    public class DocumentListRequest
    {
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }
        [Required(ErrorMessage = "Flag ID is required")]
        [JsonProperty("FlagID")]
        public string FLAG_ID { get; set; }

    }
    public class PDDDetailsRequest
    {
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }

      
    }
}
