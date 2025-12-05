using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class GetAllCollateralDetailsRequest
    {
        [Required(ErrorMessage = "LOAN_ID is required")]

        [JsonProperty("LOAN_ID")]
        public string LOAN_ID { get; set; }

    }

    public class GetUpdatedCollateralRequest
    {
        [Required(ErrorMessage = "LOAN_ID required")]
        [JsonProperty("LOAN_ID")]
        public string LOAN_ID { get; set; }
    }

    public class SOALoanDetailsRequest
    {
        [Required(ErrorMessage = "loan_id Required")]
        [JsonProperty("loan_id")]
        public string loan_id { get; set; }

    }


    public class CollataralUpdateRequest

    {
        [Required(ErrorMessage = "LOAN_ID is required")]

        [JsonProperty("LOAN_ID")]
        public string LOAN_ID { get; set; }

        [JsonProperty("ENGINE_NUMBER")]
        public string ENGINE_NUMBER { get; set; }

        [JsonProperty("CHASSIS_NUMBER")]
        public string CHASSIS_NUMBER { get; set; }

        [JsonProperty("REGISTRATION_NUMBER")]
        public string REGISTRATION_NUMBER { get; set; }

        [JsonProperty("ENTER_BY")]
        public string ENTER_BY { get; set; }

    }

    public class SendMailRequest
    {
        [Required(ErrorMessage = "loan_id Required")]
        [JsonProperty("loan_id")]
        public string loan_id { get; set; }
        public string mailto { get; set; }
        public string subject { get; set; }
        public string maildata { get; set; }
        public string file { get; set; }


    }

    public class CollataralUpdateAuthorRequest

    {
        [Required(ErrorMessage = "LOAN_ID is required")]

        [JsonProperty("LOAN_ID")]
        public string LOAN_ID { get; set; }

        [JsonProperty("APPLICATION_ID")]
        public int APPLICATION_ID { get; set; }

        [JsonProperty("ENGINE_NUMBER")]
        public string ENGINE_NUMBER { get; set; }

        [JsonProperty("CHASSIS_NUMBER")]
        public string CHASSIS_NUMBER { get; set; }

        [JsonProperty("REGISTRATION_NUMBER")]
        public string REGISTRATION_NUMBER { get; set; }

        [JsonProperty("AUTHORIZED_BY")]
        public string AUTHORIZED_BY { get; set; }

        [JsonProperty("Flag")]
        public string Flag { get; set; }


    }


}
