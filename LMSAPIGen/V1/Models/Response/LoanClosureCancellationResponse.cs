using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class LoanClosureCancellationResponse : BaseResponse
    {
        public List<CustLoanProperties> loanDataList { get; set; }
    }
    public class getLoanClosureCancellationDataResponse : BaseResponse
    {
        public string outputMessage { get; set; }
        //public List<SettlementtDtlProperties> SettlementList;
        public List<LoanClosureCancellationGetProperties> SettlementList;
    }
    public class PostLoanClosureCancellationDataResponse : BaseResponse
    {
        public string outputMessage { get; set; }
    }
    public class getLoanClosureCancellationDataApprovalResponse : BaseResponse
    {
        public string outputMessage { get; set; }
        //public List<SettlementtDtlProperties> SettlementList;
        public List<LoanClosureCancellationApprovalProperties> SettlementList;
    }
    public class getLoanClosureCancellationTerminationviewerResponse : BaseResponse
    {
        public string outputMessage { get; set; }
        public List<getLoanClosureCancellationTerminationviewerProperties> SettlementList;
        public List<WaiverBifuricationProperties> loanDataList;
        public List<loansettleadditionalchargeProperties> loanChargeList;
    }
    public class getLoanClosureCancellationTerminationviewerResponse1 : BaseResponse
    {
        public string outputMessage { get; set; }
        public List<getLoanClosureCancellationTerminationviewerProperties1> SettlementList;
        public List<WaiverBifuricationProperties> loanDataList;
        public List<loansettleadditionalchargeProperties> loanChargeList;
    }
}
