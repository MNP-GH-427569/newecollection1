using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
namespace LMSAPI.V1.Models.Request
{
    public class CustomerAddRequest
    {

        [Required(ErrorMessage = Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_0, 99, ErrorMessage = Invalid.firmID)]
        public int FirmId { get; set; }
        [Required(ErrorMessage = Required.branchID)]
        [Range(Constants.Ints.rangeValidatorFrom_0, 9999, ErrorMessage = Invalid.branchID)]
        public int BranchId { get; set; }
        //[RegularExpression("^[0-9]+$", ErrorMessage = Invalid.Customer)]
        public string CustomerId { get; set; }
        [Required(ErrorMessage = Required.transactionFlag)]
        [MaxLength(1, ErrorMessage = Invalid.transactionFlag)]
        [RegularExpression(@"^[A|M]{1}$", ErrorMessage = Invalid.transactionFlag)]
        public string TransactionFlag { get; set; } //A or M

        //public CustomerPrimaryData customerPrimaryData { get; set; }
        //public List<CustomerAddressData> customerAddressDatas { get; set; }
        //public List<CustomerIdentityData> customerIdentityDatas { get; set; }
     
        //public string CustomerPhoto { get; set; }
        //[RegularExpression(@"^([a-zA-Z.]*)+$", ErrorMessage = Invalid.fileType)]
        //public string FileExtension { get; set; }

    }

    public class AddressEntryRequest
    {
        [Required(ErrorMessage = Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_0, 99, ErrorMessage = Invalid.firmID)]
        public int FirmId { get; set; }
        [Required(ErrorMessage = Required.branchID)]
        [Range(Constants.Ints.rangeValidatorFrom_0, 9999, ErrorMessage = Invalid.branchID)]
        public int BranchId { get; set; }
       // [RegularExpression("^[0-9]+$", ErrorMessage = Invalid.Customer)]
        public string CustomerId { get; set; }
        //public List<CustomerAddressData> customerAddressDatas { get; set; }
        //[Required(ErrorMessage = Required.enterBy)]
        //[RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = Invalid.enterBy)]
        //public string EnterBy { get; set; }
    }

    public class IdentityEntryRequest
    {
        [Required(ErrorMessage = Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_0, 99, ErrorMessage = Invalid.firmID)]
        public int FirmId { get; set; }
        [Required(ErrorMessage = Required.branchID)]
        [Range(Constants.Ints.rangeValidatorFrom_0, 9999, ErrorMessage = Invalid.branchID)]
        public int BranchId { get; set; }
        //[RegularExpression("^[0-9]+$", ErrorMessage = Invalid.Customer)]
        public string CustomerId { get; set; }
        //public List<CustomerIdentityData> customerIdentityDatas { get; set; }
        //[Required(ErrorMessage = Required.enterBy)]
        //[RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = Invalid.enterBy)]
        //public string EnterBy { get; set; }
    }
}
