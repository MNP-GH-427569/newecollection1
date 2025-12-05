using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.CustomerValidationMessages;
using static GlobalValues.GlobalVariables;

namespace LMSAPIGen.V1.Models.Request
{
    public class DDFRepaymentRequest
    {

        [JsonProperty("Loan_Id")]
        public string Loan_Id { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]

        [JsonProperty("FirmID")]
        public string FIRM_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]

        [JsonProperty("ProductID")]
        public string PRODUCT_ID { get; set; }

        //[JsonProperty("FunctionID")]
        //public int FUNCTION_ID { get; set; }

    }

    public class GetDDFRepaymentScheduleRequest
    {
        [JsonProperty("Loan_Id")]
        public string Loan_Id { get; set; }

        [JsonProperty("ROI")]
        public string ROI { get; set; }



    }

    public class GetDDFgetAllLoanRequest
    {

        [JsonProperty("Loan_Id")]
        public string Loan_Id { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]

        [JsonProperty("FirmID")]
        public string FIRM_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]

        [JsonProperty("ProductID")]
        public string PRODUCT_ID { get; set; }

        //[JsonProperty("FunctionID")]
        //public int FUNCTION_ID { get; set; }

    }
    public class DDFExistingRepaymentRequest
    {

        [JsonProperty("Loan_Id")]
        public string Loan_Id { get; set; }



    }

    public class xlBulkUploadRequest
    {


        [JsonProperty("excel_name")]
        public string excel_name { get; set; }


    }
    public class ddfBulkUploadRequest
    {



        [JsonProperty("excel_name")]
        public string excel_name { get; set; }



        [JsonProperty("entered_by")]

        public string entered_by { get; set; }

        [JsonProperty("product_id")]
        public int PRODUCT_ID { get; set; }


        public List<DdfeBulk> ddfBulk { get; set; }
    }
    public class DdfeBulk
    {
        [StringLength(25, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid loan no")]
        public string Loan_Id { get; set; }


        [JsonProperty("irr")]
        public decimal irr { get; set; }

    }
    public class GetDDFRequest
    {
        public string From_date { get; set; }
        public string To_date { get; set; }
        public string partner_name { get; set; }

        public string flag { get; set; }


    }

}