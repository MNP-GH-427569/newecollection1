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
   
    public class DisbursementDataRequest
    {
        #region Declaration


        //[Required(ErrorMessage = "Branch ID is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid Branch ID")]
        [JsonProperty("BranchID")]
        public string BRANCH_ID { get; set; }

        //[Required(ErrorMessage = "From Date is required")]
        [JsonProperty("FromDate")]
        public string FROM_DATE { get; set; }

        //[Required(ErrorMessage = "To Date is required")]
        [JsonProperty("ToDate")]
        public string TO_DATE { get; set; }

        #endregion

    }

    public class DisbursementReportRequest
    {
        #region Declaration


        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public string Product_ID { get; set; }

        //[Required(ErrorMessage = "Firmid is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, 4, ErrorMessage = "Please use valid firmid")]
        [JsonProperty("firmid")]
        public string FIRM_ID { get; set; }

        #endregion

    }

}
