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
    public class HolidayMasterRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
      
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.State)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.State)]
       
        [JsonProperty("StateID")]
        public int STATE_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]
      
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }

        [Required(ErrorMessage = "Holiday Type is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid holiday type")]
        [JsonProperty("HolidayTypeID")]
        public int HOLIDAY_TYPE_ID { get; set; }

        [Required(ErrorMessage = "Holiday Description is required")]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid description")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [JsonProperty("HolidayDescription")]
        public string HOLIDAY_DESCRIPTION { get; set; }


        //[RegularExpression(Constants.Strings.dateFormat, ErrorMessage = "Please use valid date")]
        [JsonProperty("HolidayDate")]
        public DateTime HOLIDAY_DATE{ get; set; }

       
        [Range(Constants.Ints.rangeValidatorFrom_0, 7, ErrorMessage = "Please use valid Weekly off day")]
       
        [JsonProperty("WeeklyOffDay")]
        public int WEEKLY_OFF_DAY { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]
      
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid holiday id")]
       
        [JsonProperty("HolidayID")]
        public int HOLIDAY_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }

    }
}
