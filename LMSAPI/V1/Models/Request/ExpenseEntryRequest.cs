using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.CustomerValidationMessages;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.Models.Request
{
    public class ExpenseEntryRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Invalid Firm ID")]
        [JsonProperty("FirmID")]
        public int firmId { get; set; }

        public string userId { get; set; }
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        [Range(Constants.Ints.rangeValidatorFrom_0, 9999, ErrorMessage = Invalid.branchID)]
        public int branchId { get; set; }
        public string excelName { get; set; }

        public List<ExpenseEntry> ExpenseEntry { get; set; }
    }
    public class ExpenseEntry
    {

        [Range(Constants.Ints.rangeValidatorFrom_0, 9999, ErrorMessage = Invalid.branchID)]
        public int branchId { get; set; }

        public string branch_name { get; set; }

        //[Required(ErrorMessage = "Main Account is required")]
        public string main_account { get; set; }

        //[Required(ErrorMessage = "Account Name is required")]
        public string account_name { get; set; }

        //[Required(ErrorMessage = "Sub Account is required")]
        public string sub_account { get; set; }

        //[Required(ErrorMessage = "Debit is required")]
        public decimal debit { get; set; }

        //[Required(ErrorMessage = "Credit is required")]
        public decimal credit { get; set; }

        //[Required(ErrorMessage = "Description is required")]
        [StringLength(100, ErrorMessage = Invalid.validName)]
        //[RegularExpression(Constants.Strings.description)]
        public string description { get; set; }

        public string reference_id { get; set; }

        public string segment_id { get; set; }

        public string expense_type { get; set; }
        public string expense_name { get; set; }
        public string payment_party_name { get; set; }
        // [DataType(DataType.Date), DisplayFormat(DataFormatString = "{dd/mm/yyyy}", ApplyFormatInEditMode = true)]
        public string trans_date { get; set; }



    }
}

