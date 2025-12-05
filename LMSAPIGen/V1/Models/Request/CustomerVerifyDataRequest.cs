using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace LMSAPIGen.V1.Models.Request
{
    public class CustomerVerifyDataRequest
    {
        [Required(ErrorMessage = "Customer ID is required")]
        [StringLength(30, ErrorMessage = "Please use a valid Customer ID")]
        public string custId { get; set; }
        public string CustomerName { get; set; }
        public string PANHolderName { get; set; }
        public string BankAccountHolderName { get; set; }
        public int SourecID { get; set; }
        public decimal PANMatch { get; set; }
        public decimal BankMatch { get; set; }
        public int EnterBy { get; set; }
    }
}
