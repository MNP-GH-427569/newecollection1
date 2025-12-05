using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;

namespace LMSAPI.V1.Models.Response
{
    public class InstCollectionResponse : BaseResponse
    {

        public List<InstallmentPendingProperties> instPendingList { get; set; }
        public List<PendingCollectionProperties> pendingCollList { get; set; }
        public List<PendingChargeProperties> pendingChgList { get; set; }
        public List<LoanOutstandingProperties> outstandingData { get; set; }
        public List<PaymentModeProperties> paymentModeList { get; set; }
        public List<LoanSearchProperties> loanDataList { get; set; }
        public string outputMessage { get; set; }
        public int outputFlag { get; set; }
    }
    public class InstCollectionResponse1 : BaseResponse
    {

        public List<InstallmentPendingProperties> instPendingList { get; set; }
        public List<PendingCollectionProperties> pendingCollList { get; set; }
        public List<PendingChargeProperties> pendingChgList { get; set; }
        public List<LoanOutstandingProperties> outstandingData { get; set; }
        public List<PaymentModeProperties> paymentModeList { get; set; }
        public List<LoanSearchProperties> loanDataList { get; set; }
        public string outputMessage { get; set; }
        public int outputFlag { get; set; }
    }
}
