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
    public class SchemeDataRequest
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]       
        [JsonProperty("FirmID")]
        public string FIRM_ID { get; set; }

        //[Required(ErrorMessage = "Employment type is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "please use valid employment type")]
        [JsonProperty("EmploymentType")]
        public string EMPLOYMENT_TYPE { get; set; }
    

        //[Required(ErrorMessage = "Employer id is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "please use valid employer id")]
        [JsonProperty("EmployerID")]
        public string EMPLOYER_ID { get; set; }

        //[Required(ErrorMessage = "Branch is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "please use valid branch id")]
        [JsonProperty("BranchID")]
        public string BRANCH_ID { get; set; }

        //[Required(ErrorMessage = "Asset category is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid asset category")]
        [JsonProperty("AssetCategoryID")]
        public string ASSET_CATEGORY { get; set; }

        //[Required(ErrorMessage = "Age is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, 100, ErrorMessage = "please use valid age")]
        [JsonProperty("Age")]
        public string AGE { get; set; }

        //[Required(ErrorMessage = "Gender is required")]
        //[RegularExpression(Constants.Strings.genderFormat, ErrorMessage = "Please use valid gender")]
        [JsonProperty("Gender")]
        public string GENDER { get; set; }

        //[Required(ErrorMessage = "Scheme type is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, 3, ErrorMessage = "Please use valid scheme type ")]
        [JsonProperty("SchemeType")]
        public string SCHEME_TYPE { get; set; }

        //[Required(ErrorMessage = "Type of scheme is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, 3, ErrorMessage = "Please use valid Type of scheme")]
        [JsonProperty("TypeofScheme")]
        public string TYPE_OF_SCHEME { get; set; }

        [Required(ErrorMessage = "Product id is required")]
       
        [JsonProperty("ProductId")]
        public string ProductId { get; set; }

        //[Required(ErrorMessage = "Application Id is required")]
        //[Range(1000, int.MaxValue, ErrorMessage = "Please use valid Application ID")]
        public string ApplicationId { get; set; }
    }
}
