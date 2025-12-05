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
    public class CollectionReportRequest
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]      
        [JsonProperty("FirmID")]
        public string FIRM_ID { get; set; }

        
        //[StringLength(16, ErrorMessage = Invalid.validName)]
        //[RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid loan no")]
        [JsonProperty("LoanNo")]
        public string LOAN_NO { get; set; }

        //[Required(ErrorMessage = "From date is required")]
        //[DataType(DataType.Date, ErrorMessage = "Please use valid date"), DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        [JsonProperty("FromDt")]
        public string FROM_DT { get; set; }

        //[Required(ErrorMessage = "To date is required")]
        //[DataType(DataType.Date, ErrorMessage = "Please use valid date"), DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        [JsonProperty("ToDt")]
        public string TO_DT { get; set; }

    }
}
