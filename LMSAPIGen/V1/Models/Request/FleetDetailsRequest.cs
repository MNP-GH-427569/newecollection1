using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Request
{
    public class FleetDetailsRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]       
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]    
        [JsonProperty("ProductID")]
        public int Product_ID { get; set; }


        [Required(ErrorMessage = "Application id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage ="Please use valid application id")]
        [JsonProperty("ApplicationID")]
        public int APPLICATION_ID { get; set; }
    

        [Required(ErrorMessage = "Registration no is required")]
        [StringLength(25, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Registration no")]
        [JsonProperty("RegistrationNo")]
        public string REGISTRATION_NO { get; set; }

        [Required(ErrorMessage = "Asset model is required")]
        [StringLength(25, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid asset model")]
        [JsonProperty("AssetModal")]
        public string ASSET_MODAL { get; set; }

        [Required(ErrorMessage = "Month of manufacturing is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid month of manufacturing")]
        [JsonProperty("MonthofMfrg")]
        public int MONTH_OF_MANUFACTURING { get; set; }


        [Required(ErrorMessage = "Year of manufacturing is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid year of manufacturing")]
        [JsonProperty("YearofMfrg")]
        public int YEAR_OF_MANUFACTURING { get; set; }


        [Required(ErrorMessage = "Body type is required")]
        [StringLength(30, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid body type")]
        [JsonProperty("BodyType")]
        public string BODY_TYPE { get; set; }

        [Required(ErrorMessage = "Finance mode is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid finance mode")]
        [JsonProperty("FinanceMode")]
        public int FINANCE_MODE { get; set; }


        [Required(ErrorMessage = "Owner name is required")]
        [StringLength(100, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Owner name")]
        [JsonProperty("OwnerName")]
        public string OWNER_NAME { get; set; }

        [Required(ErrorMessage = "Relationship is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid relationship")]
        [JsonProperty("RelationShip")]
        public int RELATIONSHIP_BORROWER { get; set; }

        [DataType(DataType.Date), DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        [JsonProperty("DateofOwnerShip")]
        public DateTime? DATE_OF_OWNERSHIP { get; set; }


        [JsonProperty("TrackValidationMethod")]
        public int TRACK_VALIDATION_METHOD { get; set; }

        
       
        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "Please use valid Track validation method")]
        [JsonProperty("SOACollected")]
        public int SOA_COLLECTED { get; set; }
       
      

       
        [StringLength(100, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Financier Name")]
        [JsonProperty("FinancierName")]
        public string FINANCIER_NAME { get; set; }

        [Required(ErrorMessage = "Loan Amount is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }


        [Required(ErrorMessage = "EMI Amount is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("EMIAmount")]
        public decimal EMI_AMOUNT { get; set; }

       
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid RTR Validation done or not")]
        [JsonProperty("RTRValidationdone")]
        public int RTR_VALIDATION_DONE { get; set; }


        [DataType(DataType.Date), DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        [JsonProperty("EMIStartDate")]
        public DateTime? EMI_START_DATE { get; set; }

        [DataType(DataType.Date), DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        [JsonProperty("EMIEndDate")]
        public DateTime? EMI_END_DATE { get; set; }

        [Required(ErrorMessage = "Tenure is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid tenure")]
        [JsonProperty("Tenure")]
        public int TENURE { get; set; }


        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid installment paid")]
        [JsonProperty("InstPaid")]
        public int INST_PAID { get; set; }


        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid average delay")]
        [JsonProperty("AverageDelay")]
        public string AVERAGE_DELAY { get; set; }


        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid peak delay")]
        [JsonProperty("PeakDelay")]
        public string PEAK_DELAY { get; set; }


        [Required(ErrorMessage = "CRV is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("CRV")]
        public decimal CRV { get; set; }


        [Required(ErrorMessage = "Eligible CRV is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("EligibleCRV")]
        public decimal ELIGIBLE_CRV { get; set; }

        

      

     


      
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid RTR")]
        [JsonProperty("RTR")]
        public int RTR { get; set; }

       
        [StringLength(75, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid FFR")]
        [JsonProperty("FFR")]
        public string FFR { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }

    }
}
