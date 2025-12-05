using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class PaymentModeResponse : BaseResponse
    {
        public List<PaymentModeProperties> paymentModeList;
        public List<CommonMasterProperties> statusList { get; set; }     
        public List<AccountSearchProperties> accountNoList { get; set; }
    }
    public class GetPaymentModeResponse : BaseResponse
    {
        public List<GetpaymentModesProperties> paymentModes { get; set; }
    }
    public class SubAccountSResponse : BaseResponse
    {
        public int accountNo { get; set; }
        public List<SubAccountSearchProperties> accountList;
    }
}
