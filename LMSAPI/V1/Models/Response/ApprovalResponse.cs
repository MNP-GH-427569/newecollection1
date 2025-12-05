using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Response
{
    public class ApprovalResponses : BaseResponse
    {
        public string outputMessage { get; set; }
        public List<LoanDashboardProperties> loandashboardList { get; set; }
        public List<ReceiveProperties> receiveList { get; set; }
        //public List<SettlementtDtlProperties> SettlementList;
        //public List<CollRequestDataProperties> collReqDataList { get; set; }
        //public List<UserDataProperties> userList { get; set; }
        //public List<LoanMarkingProperties> LoanList { get; set; }
        //public List<CustLoanProperties> loanDataList { get; set; }
        //public List<WaiverProperties> waiveList;



    }
}
