using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Response
{
    public class ClosedloandetailResponse : BaseResponse
    {
        public string outputMessage { get; set; }
        public List<ClosedloandetailProperties> Closedloanlist;       
    }
    public class GetClosedLoanTerminationviewerResponse : BaseResponse
    {
        public string outputMessage { get; set; }
        public List<GetClosedLoanTerminationviewerProperties> Terminationviewerlist;
        public List<WaiverBifuricationProperties> loanDataList;
        public List<loansettleadditionalchargeProperties> loanChargeList;
    }

    public class JsuitCostConfirmationResponse : BaseResponse
    {
        public string remarks { get; set; }
        public int count { get; set; }

    }
}
