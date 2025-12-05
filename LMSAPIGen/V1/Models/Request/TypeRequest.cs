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
    public class TypeRequest
    {


        #region Declaration     
        //[Required(ErrorMessage = "Type id is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valie type id")]
        [JsonProperty("TypeID")]
        public string TYPE_ID { get; set; }


        //[Required(ErrorMessage = "Table name is required")]
        //[StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
       // [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid table name")]
        [JsonProperty("TableName")]
        public string TABLE_NAME { get; set; }

        //[Required(ErrorMessage = "Display Field is required")]
        //[StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
       // [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid display field")]
        [JsonProperty("DisplayField")]
        public string DISPLAY_FIELD { get; set; }

        //[Required(ErrorMessage = "Value Field is required")]
        //[StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
      //  [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid value field")]
        [JsonProperty("ValueField")]
        public string VALUE_FIELD { get; set; }

       
        #endregion
    }
   
}
