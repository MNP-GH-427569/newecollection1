using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
namespace LMSAPIGen.V1.Models.Response
{
    public class RepaymentConfigResponse:BaseResponse
    {
        public List<RepaymentConfigProperties> repaymentConfigList { get; set; }
        public List<PaymentModeProperties> paymentModeList { get; set; }

        public List<CommonMasterProperties> repaymentModeList { get; set; }
        public List<CommonMasterProperties> statusList { get; set; }
    }
}
