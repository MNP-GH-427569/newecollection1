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
   
    public class DueDateChangeRequest
    {
        #region Declaration
        [Required(ErrorMessage = "Loan No is required")]
        [StringLength(16, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid loan no")]
        [JsonProperty("LoanNo")]
        public string LOAN_NO { get; set; }

        [Required(ErrorMessage = "Current due date is required")]
        public Int32 CURRENT_DUE_DATE { get; set; }

        [Required(ErrorMessage = "Proposed due date is required")]
        public Int32 PROPOSED_DUE_DATE { get; set; }

        [Required(ErrorMessage = "Please enter reason")]
        [JsonProperty("Reason")]
        public string REASON { get; set; }
            
        [Required(ErrorMessage = "User Id is required")]
        [JsonProperty("UserID")]
        public string USER_ID { get; set; }
        #endregion

    }
    public class DueDateChangeGapDaysRequest
    {
        [JsonProperty("LoanId")]
        public string LOAN_ID { get; set; }

        [JsonProperty("DueDate")]
        public string DUE_DATE { get; set; }

        [JsonProperty("DUE_DAY")]
        public int DUE_DAY { get; set; }
    }
    public class DueDateChangePostRequest
    {
        public string loan_id { get; set; }
        public int product_id { get; set; }
        public int firm_id { get; set; }
        public int branch_id { get; set; }
        public string input_data { get; set; }
        public string User_id { get; set; }
        public string attachement { get; set; }
        public string attachement_Ext { get; set; }
        public string attachement_type { get; set; }
        public string attachementName { get; set; }
        public int flag { get; set; }

    }
    public class DueDateChangeGetApprovalRequest
    {
        public string loan_id { get; set; }
        public int product_id { get; set; }
        public int firm_id { get; set; }
        public int branch_id { get; set; }
        public string User_id { get; set; }
        
    }
    public class BlkDueDateChangePostRequest
    {

        [JsonProperty("excel_name")]
        public string excel_name { get; set; }



        [JsonProperty("entered_by")]

        public string entered_by { get; set; }

        
      

        public int flag { get; set; }


        public int FIRM_ID { get; set; }

        //public int BRANCH_ID { get; set; }

        //[JsonProperty("LoanId")]
        //public string LOAN_ID { get; set; }

        //[JsonProperty("DueDate")]
        //public string DUE_DATE { get; set; }

        //[JsonProperty("DUE_DAY")]
        //public int DUE_DAY { get; set; }

        public List<BlkDueDate> DueDateBulk { get; set; }

    }

    public class BlkDueDate
    {
        [StringLength(25, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid loan no")]
  
        [JsonProperty("LoanId")]
        public string LOAN_ID { get; set; }

      

        [JsonProperty("DUE_DAY")]
        public int DUE_DAY { get; set; }

        public int PRODUCT_ID { get; set; }

        //public string CUSTOMER_ID { get; set; }

        //public string CUSTOMER_NAME { get; set; }

        //public DateTime LOAN_DATE { get; set; }

        //public int LOAN_AMOUNT { get; set; }

        //public int INSTALLMENT_PAID { get; set; }


        //public int CURRENT_DUE { get; set; }

        public string Next_Due_Date { get; set; }

        //public int GAP_DAYS_INTEREST { get; set; }

        //public DateTime NEXT_DUE_DATE { get; set; }

        //public int GAP_DAYS_INTEREST_AMOUNT { get; set; }

        public int ADDITIONAL_CHARGES { get; set; }

        //public DateTime TRANSACTION_DATE { get; set; }

        //public DateTime RESCHEDULING_EFFECTIVE_DATE { get; set; }

        public string GAP_DAYS_INTEREST_TREATMENT { get; set; }

        //public int INSTALLMENT_AMOUNT { get; set; }

        public string REASON { get; set; }

        public string COMMENTS { get; set; }

        public string TREATMENT_DETAILS { get; set; }

    }
    public class xlDueDateBulkUploadRequest
    {
        [JsonProperty("excel_name")]
        public string excel_name { get; set; }
    }
}
