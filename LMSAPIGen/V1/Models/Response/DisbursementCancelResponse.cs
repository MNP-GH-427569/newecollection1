using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class DisbursementCancelResponse : BaseResponse
    {
        public string outputMessage { get; set; }
    }
    public class DisbursementCancelGetResponse : BaseResponse
    {
        public List<DisbursementCancelGetProperties> DisbursementCancelList { get; set; }

        public string outputMessage { get; set; }
    }
    public class LoanCancellationRefundGetResponse : BaseResponse
    {
        public List<LoanCancellationRefundProperties> LoanCancellationRefundList { get; set; }

        public string outputMessage { get; set; }
    }
    public class DDUpdateGetResponse : BaseResponse
    {
        public List<DDUpdateGetListProperties> ddupdateget { get; set; }
        public List<DDchequeGetListProperties> ddchequeget { get; set; }
        public List<DDApprovalGetProperties> ddapprovalget { get; set; }

    }
    public class DDupdatePostResponse : BaseResponse
    {
        public int flag { get; set; }
        public string Message { get; set; }
    }
    public class DDPaymentViewerResponse : BaseResponse
    {
        public List<DDPaymentViewerProperties> paymentViewer { get; set; }

    }
    public class DDApprovalDashboardResponse : BaseResponse
    {
        public List<DDApprovalDashboardProperties> dashboardList { get; set; }
    }
}
