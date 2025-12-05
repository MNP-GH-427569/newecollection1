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
    public class ReschedulingRequest
    {
        [Required(ErrorMessage = "Firmid is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, 4, ErrorMessage = "Please use valid firmid")]
        [JsonProperty("firmid")]
        public int FIRM_ID { get; set; }

        [JsonProperty("BranchId")]
        public int branch_id { get; set; }

        [JsonProperty("ModuleId")]
        public int module_id { get; set; }

        [JsonProperty("Inputdata")]
        public string inputdata { get; set; }
    }

    public class ReschedulingInputRequest
    {
        [Required(ErrorMessage = "Firmid is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, 4, ErrorMessage = "Please use valid firmid")]
        [JsonProperty("firmid")]
        public int FIRM_ID { get; set; }

        [JsonProperty("BranchId")]
        public int branch_id { get; set; }

        [JsonProperty("ModuleId")]
        public int module_id { get; set; }

        [JsonProperty("Inputdata")]
        public string inputdata { get; set; }

        [JsonProperty("UserId")]
        public string userid { get; set; }
        [JsonProperty("Reason")]
        public string Reason { get; set; }
        [JsonProperty("LoanID")]
        public string LoanID { get; set; }
        [JsonProperty("Flag")]
        public int flag { get; }
        public string attachement { get; set; }
        public string attachement_Ext { get; set; }
        public string attachement_type { get; set; }
        public string attachementName { get; set; }
    }
    public class ReschedulingGetRequest
    {
        
        [JsonProperty("LoanId")]
        public string loan_id { get; set; }

        
    }
    public class getRescheduledetailsForEntryRequest
    {
        public string loan_id { get; set; }
        public int firm_id { get; set; }
        public int product_id { get; set; }
        public int branch_id { get; set; }
    }
    public class getReschedulecancelForEntryRequest
    {
        public string loan_id { get; set; }
        public int firm_id { get; set; }
        public int product_id { get; set; }
        public int branch_id { get; set; }
    }
    public class ReschedulecancelPostRequest
    {
        [JsonProperty("firmid")]
        public int FIRM_ID { get; set; }
        [JsonProperty("BranchId")]
        public int branch_id { get; set; }
        [JsonProperty("ModuleId")]
        public int module_id { get; set; }
        [JsonProperty("Inputdata")]
        public string inputdata { get; set; }
        [JsonProperty("UserId")]
        public string userid { get; set; }     
        [JsonProperty("LoanID")]
        public string LoanID { get; set; }
        [JsonProperty("attachement")]
        public string attachement { get; set; }
        [JsonProperty("attachement_Ext")]
        public string attachement_Ext { get; set; }
        [JsonProperty("attachement_type")]
        public string attachement_type { get; set; }
        [JsonProperty("attachementName")]
        public string attachementName { get; set; }
    }

    public class getEmiReschedulecancelForEntryRequest
    {
        public string loan_id { get; set; }
        public int firm_id { get; set; }
        public int product_id { get; set; }
        public int branch_id { get; set; }
    }


    public class getROIReschedulecancelForEntryRequest
    {
        public string loan_id { get; set; }
        public int firm_id { get; set; }
        public int product_id { get; set; }
        public int branch_id { get; set; }
    }
    public class getEmiRescheduledetailsForEntryRequest
    {
        public string loan_id { get; set; }
        public int firm_id { get; set; }
        public int product_id { get; set; }
        public int branch_id { get; set; }
    }
    public class getROIRescheduledetailsForEntryRequest
    {
        public string loan_id { get; set; }
        public int firm_id { get; set; }
        public int product_id { get; set; }
        public int branch_id { get; set; }
    }
    public class EmiReschedulingInputRequest
    {
        [Required(ErrorMessage = "Firmid is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, 4, ErrorMessage = "Please use valid firmid")]
        [JsonProperty("firmid")]
        public int FIRM_ID { get; set; }

        [JsonProperty("BranchId")]
        public int branch_id { get; set; }

        [JsonProperty("ModuleId")]
        public int module_id { get; set; }

        [JsonProperty("Inputdata")]
        public string inputdata { get; set; }

        [JsonProperty("UserId")]
        public string userid { get; set; }
        [JsonProperty("Reason")]
        public string Reason { get; set; }
        [JsonProperty("LoanID")]
        public string LoanID { get; set; }
        [JsonProperty("Flag")]
        public int flag { get; }
        public string attachement { get; set; }
        public string attachement_Ext { get; set; }
        public string attachement_type { get; set; }
        public string attachementName { get; set; }
    }
    public class ROIReschedulingInputRequest
    {
        [Required(ErrorMessage = "Firmid is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, 4, ErrorMessage = "Please use valid firmid")]
        [JsonProperty("firmid")]
        public int FIRM_ID { get; set; }

        [JsonProperty("BranchId")]
        public int branch_id { get; set; }

        [JsonProperty("ModuleId")]
        public int module_id { get; set; }

        [JsonProperty("Inputdata")]
        public string inputdata { get; set; }

        [JsonProperty("UserId")]
        public string userid { get; set; }
        [JsonProperty("Reason")]
        public string Reason { get; set; }
        [JsonProperty("LoanID")]
        public string LoanID { get; set; }
        [JsonProperty("Flag")]
        public int flag { get; }
        public string attachement { get; set; }
        public string attachement_Ext { get; set; }
        public string attachement_type { get; set; }
        public string attachementName { get; set; }
    }
    public class EmiReschedulingRequest
    {
        [Required(ErrorMessage = "Firmid is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, 4, ErrorMessage = "Please use valid firmid")]
        [JsonProperty("firmid")]
        public int FIRM_ID { get; set; }

        [JsonProperty("BranchId")]
        public int branch_id { get; set; }

        [JsonProperty("ModuleId")]
        public int module_id { get; set; }

        [JsonProperty("Inputdata")]
        public string inputdata { get; set; }
    }
    public class ROIReschedulingRequest
    {
        [Required(ErrorMessage = "Firmid is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, 4, ErrorMessage = "Please use valid firmid")]
        [JsonProperty("firmid")]
        public int FIRM_ID { get; set; }

        [JsonProperty("BranchId")]
        public int branch_id { get; set; }

        [JsonProperty("ModuleId")]
        public int module_id { get; set; }

        [JsonProperty("Inputdata")]
        public string inputdata { get; set; }
    }
}
