using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;
using static GlobalValues.GlobalValidationMessages;
using LMSAPI.V1.Models.Properties;


namespace LMSAPI.V1.Models.Request
{
    public class OccupationMasterRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]      
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = "Occupation is required")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid occupation")]
        [JsonProperty("Occupation")]
        public string OCCUPATION { get; set; }

        [Required(ErrorMessage = "Profile type is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = "Please use valid profile type")]       
        [JsonProperty("ProfileType")]
        public int PROFILE_TYPE { get; set; }

        [Required(ErrorMessage = "Caution profile or not is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage ="Please use valid caution profile")]     
        [JsonProperty("IsCautionProfile")]
        public int IS_CAUTION_PROFILE { get; set; }

        [Required(ErrorMessage = "Minimum age is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, 100, ErrorMessage = "Please use valid minimum age")]
        [JsonProperty("MinAge")]
        public int MIN_AGE { get; set; }


        [Required(ErrorMessage = "Maximum age is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, 100, ErrorMessage = "Please use valid maximum age")]
        [JsonProperty("MaxAge")]
        public int MAX_AGE { get; set; }


        [Required(ErrorMessage = "Experience is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, 100, ErrorMessage = "Please use valid experience years")]
        [JsonProperty("ExpYears")]
        public int EXP_YEARS { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]     
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
     

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid occupation id")]      
        [JsonProperty("OccupationID")]
        public int OCCUPATION_ID { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }
        public int productId { get; set; }
    }

    public class EmploymentDetailsRequest
    {
        [Required(ErrorMessage = "Application id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid application id")]
        [JsonProperty("ApplicationID")]
        public int APPLICATION_ID { get; set; }

        [Required(ErrorMessage = "Occupation type is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, 9999, ErrorMessage = "Please use valid occupation type")]
        [JsonProperty("OccupationType")]
        public int OCCUPATION_TYPE { get; set; }
       
        [JsonProperty("BusinessNature")]
        public string BUSINESS_NATURE { get; set; }

        [JsonProperty("CommenceYear")]
        public int COMMENCE_YEAR { get; set; }

        [JsonProperty("Location")]
        public string LOCATION { get; set; }

        [JsonProperty("TotalExp")]
        [Required(ErrorMessage = "Experience is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, 100, ErrorMessage = "Please use valid experience years")]
        public decimal TOTAL_EXP { get; set; }       

        [JsonProperty("MonthlySales")]     
        public decimal MONTHLY_SALES { get; set; }

        [JsonProperty("MonthlyProfit")]
        public decimal MONTHLY_PROFIT { get; set; }

        [JsonProperty("EmployerName")]
        public string EMPLOYER_NAME { get; set; }

        [JsonProperty("Designation")]
        public string DESIGNATION { get; set; }

        [DataType(DataType.Date), DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        [JsonProperty("JoinDate")]
        public DateTime? JOIN_DATE { get; set; }

        [JsonProperty("MonthlySalary")]
        public decimal MONTHLY_SALARY { get; set; }

        [JsonProperty("Othersdescr")]
        public string OTHERS_DESCR { get; set; }

        [JsonProperty("Income")]
        public decimal INCOME { get; set; }

        [JsonProperty("Remarks")]
        public string REMARKS { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }

    }
    public class EmploymentDocuments
    {
        [Required(ErrorMessage = "Document Id is required")]
        [Range(0, 99, ErrorMessage = "Please use a valid document")]
        public int DocumentId { get; set; }
        [Required(ErrorMessage = "Document Name is required")]
        public string DocumentName { get; set; }
        [Required(ErrorMessage = "Document is required")]
        public string Document { get; set; }
        [Required(ErrorMessage = "Document Filr format is required")]
        [RegularExpression(@"^([a-zA-Z.]*)+$", ErrorMessage = "Please use a valid document file format")]
        public string DocExtension { get; set; }

    }
    public class EmploymentDocumentProperties
    {
        public string Id { get; set; }
        public int DocumentNo { get; set; }
        public string ApplicationId { get; set; }
        public string PropertyId { get; set; }
        public string Extension { get; set; }
        public byte[] Data { get; set; }
    }
}
