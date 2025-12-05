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
    public class SchemeDataRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]       
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = "Employment type is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "please use valid employment type")]
        [JsonProperty("EmploymentType")]
        public int EMPLOYMENT_TYPE { get; set; }
    

        [Required(ErrorMessage = "Employer id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "please use valid employer id")]
        [JsonProperty("EmployerID")]
        public int EMPLOYER_ID { get; set; }

        [Required(ErrorMessage = "Branch is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "please use valid branch id")]
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }

        [Required(ErrorMessage = "Asset category is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid asset category")]
        [JsonProperty("AssetCategoryID")]
        public int ASSET_CATEGORY { get; set; }

        [Required(ErrorMessage = "Age is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, 100, ErrorMessage = "please use valid age")]
        [JsonProperty("Age")]
        public int AGE { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        [RegularExpression(Constants.Strings.genderFormat, ErrorMessage = "Please use valid gender")]
        [JsonProperty("Gender")]
        public string GENDER { get; set; }

        [Required(ErrorMessage = "Scheme type is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, 3, ErrorMessage = "Please use valid scheme type ")]
        [JsonProperty("SchemeType")]
        public int SCHEME_TYPE { get; set; }

        [Required(ErrorMessage = "Type of scheme is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, 3, ErrorMessage = "Please use valid Type of scheme")]
        [JsonProperty("TypeofScheme")]
        public int TYPE_OF_SCHEME { get; set; }

        [Required(ErrorMessage = "Product id is required")]
       
        [JsonProperty("ProductId")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Application Id is required")]
        [Range(1000, int.MaxValue, ErrorMessage = "Please use valid Application ID")]
        public int ApplicationId { get; set; }
    }
}
