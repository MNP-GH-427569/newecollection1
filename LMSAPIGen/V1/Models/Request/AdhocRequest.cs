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
    public class AdhocRequest
    {
        [Required(ErrorMessage = "Loan ID is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid loan id")]
        [JsonProperty("LoanID")]
        public int Loan_Id { get; set; }

        [Required(ErrorMessage = "User ID is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid loan id")]
        [JsonProperty("UserID")]
        public int User_Id { get; set; }

        [Required(ErrorMessage = "input data details is required")]
        [StringLength(4000, ErrorMessage = Invalid.validName)]
        [JsonProperty("InputData")]
        public string Input_Data { get; set; }

        [Required]
        [JsonProperty("InputCnt")]
        public int Input_cnt { get; set; }
    }
    public class AdhocChargeRequest
    {
        //[Required(ErrorMessage = "Firm ID is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid firm id")]
        [JsonProperty("FirmID")]
        public string Firm_Id { get; set; }

        [Required]
        [JsonProperty("StatusID")]
        public string Status_Id { get; set; }

        [Required]
        [JsonProperty("ProductID")]
        public string Product_Id { get; set; }



    }

    public class AdhocRequest1
    {
        [Required(ErrorMessage = "Loan ID is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid loan id")]
        [JsonProperty("LoanID")]
        public string LoanId { get; set; }

        [Required(ErrorMessage = "User ID is required")]
        // [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid loan id")]
        [JsonProperty("UserID")]
        public int User_Id { get; set; }

        [Required(ErrorMessage = "input data details is required")]
        [StringLength(4000, ErrorMessage = Invalid.validName)]
        [JsonProperty("InputData")]
        public string Input_Data { get; set; }

        [Required]
        [JsonProperty("InputCnt")]
        public int Input_cnt { get; set; }

        [Required]
        [JsonProperty("Enterby")]
        public string Enterby { get; set; }

        [Required]
        [JsonProperty("Enterby_Remarks")]
        public string Enterby_Remarks { get; set; }
        [Required]
        [JsonProperty("Attachment")]
        public string Attachment { get; set; }

        [Required]
        [JsonProperty("Attachment_Extention")]
        public string Attachment_Extention { get; set; }
        //[Required]
        //[JsonProperty("Request_ID")]
        //public int Request_ID { get; set; }
    }

    public class GetRequest
    {
        [Required(ErrorMessage = "Loan ID is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid loan id")]
        [JsonProperty("LoanID")]
        public string LoanId { get; set; }


    }

    public class ApproveRequest
    {
        [Required(ErrorMessage = "Loan ID is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid loan id")]
        [JsonProperty("LoanID")]
        public string LoanId { get; set; }

        [Required(ErrorMessage = "User ID is required")]
        // [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid loan id")]
        [JsonProperty("UserID")]
        public int User_Id { get; set; }

        [Required(ErrorMessage = "input data details is required")]
        [StringLength(4000, ErrorMessage = Invalid.validName)]
        [JsonProperty("InputData")]
        public string Input_Data { get; set; }

        [Required]
        [JsonProperty("InputCnt")]
        public int Input_cnt { get; set; }

        [Required]
        [JsonProperty("approvedby")]
        public string approvedby { get; set; }

        [Required]
        [JsonProperty("approved_remarks")]
        public string approved_remarks { get; set; }
        [Required]
        [JsonProperty("req_ID")]
        public int req_ID { get; set; }

        [Required]
        [JsonProperty("apprstatus")]
        public int apprstatus { get; set; }
        //[Required]
        //[JsonProperty("Request_ID")]
        //public int Request_ID { get; set; }
    }
    public class ViewerRequest
    {
        [Required(ErrorMessage = "Loan ID is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid loan id")]
        [JsonProperty("LoanID")]
        public string LoanId { get; set; }
    }

}
