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
    public class SchemePolicyRequest
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]       
        [JsonProperty("FirmID")]
        public string FIRM_ID { get; set; }

        //[Required(ErrorMessage = "Occupation type is required")]
       // [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid Occupation type")]
        [JsonProperty("OccupationType")]
        public string OCCUPATION_TYPE { get; set; }

        //[Required(ErrorMessage = "Scheme ID is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid scheme id")]
        [JsonProperty("SchemeID")]
        public string SCHEME_ID { get; set; }


        //[Required(ErrorMessage = "Experience is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "please use valid experience")]
        [JsonProperty("Experience")]
        public string EXPERIENCE { get; set; }

        //[Required(ErrorMessage = "Total Experience is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid total experience")]
        [JsonProperty("TotalExperience")]
        public string TOT_EXPERIENCE { get; set; }

        //[Required(ErrorMessage = "Negative Area is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "please use valid negative area")]
        [JsonProperty("NegativeArea")]
        public string NEGATIVE_AREA { get; set; }

        //[Required(ErrorMessage = "Asset category is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid asset category")]
        [JsonProperty("AssetCategoryID")]
        public string ASSET_CATEGORY { get; set; }

        //[Required(ErrorMessage = "Age is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, 100, ErrorMessage = "please use valid age")]
        [JsonProperty("Age")]
        public string AGE { get; set; }

        //[Required(ErrorMessage = "Residential status is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "please use valid residential status")]
        [JsonProperty("ResidentialStatus")]
        public string RESIDENTIAL_STATUS { get; set; }

        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("NetIncome")]
        public string NET_INCOME { get; set; }
    }
}
