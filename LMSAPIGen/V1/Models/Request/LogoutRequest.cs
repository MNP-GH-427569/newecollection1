using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.CustomerValidationMessages;
using static GlobalValues.GlobalVariables;

namespace LMSAPIGen.V1.Models.Request
{
    public class LogoutRequest
    {
        //[Required(ErrorMessage = Required.empCode)]
        //[RegularExpression(Constants.Strings.numberFormat, ErrorMessage = Invalid.empCode)]
        //public string employeeCode { get; set; }

        [Required(ErrorMessage = "Employee code is required")]
        [StringLength(10, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid employee code")]   
        public string employeeID { get; set; }


        [Required(ErrorMessage = Required.token)]
        public string token { get; set; }
    }
}
