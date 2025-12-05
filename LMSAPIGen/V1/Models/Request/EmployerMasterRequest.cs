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
    public class EmployerMasterRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]       
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
    

        [Required(ErrorMessage = "Employer Code is required")]
        [StringLength(6, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Employer code")]
        [JsonProperty("EmployerCode")]
        public string EMPLOYER_CODE { get; set; }

        [Required(ErrorMessage = "Employer Name is required")]
        [StringLength(100, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid employer name")]
        [JsonProperty("EmployerName")]
        public string EMPLOYER_NAME { get; set; }


        [Required(ErrorMessage = "Business nature is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "please use valid business nature")]
        [JsonProperty("BusinessNature")]
        public int BUSINESS_NATURE { get; set; }

        [Required(ErrorMessage = "Sector is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid sector")]
        [JsonProperty("Sector")]
        public int SECTOR { get; set; }

        [Required(ErrorMessage = "Industry is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid industry")]
        [JsonProperty("IndustryID")]
        public int INDUSTRY_ID { get; set; }

        [Required(ErrorMessage = "Sub Industry is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid sub industry")]
        [JsonProperty("SubIndustryID")]
        public int SUB_INDUSTRY_ID { get; set; }

        [Required(ErrorMessage = "Super group is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid super group")]
        [JsonProperty("SuperGroup")]
        public int SUPER_GROUP { get; set; }

        [Required(ErrorMessage = "Company type is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid company type")]
        [JsonProperty("CompanyType")]
        public int COMPANY_TYPE { get; set; }

        [Required(ErrorMessage = "Employer category is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid employer category")]
        [JsonProperty("EmployerCategory")]
        public int EMPLOYER_CATEGORY { get; set; }

        [Required(ErrorMessage = "Base company or not is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0,1, ErrorMessage = "please use valid base company or not")]
        [JsonProperty("IsBaseCompany")]
        public int IS_BASE_COMPANY { get; set; }

       // [Required(ErrorMessage = "Website is required")]
       // [StringLength(100, ErrorMessage = Invalid.validName)]
    //    [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid website")]
        [JsonProperty("Website")]
        public string WEBSITE { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]       
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid employer id")]
        [JsonProperty("EmployerID")]
        public int EMPLOYER_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }

    }
}
