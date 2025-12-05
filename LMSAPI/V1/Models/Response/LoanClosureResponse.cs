using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;

namespace LMSAPI.V1.Models.Response
{
    public class LoanClosureResponse : BaseResponse
    {
        public string outputMessage { get; set; }
    }

    public class LoanClosureGetResponse : BaseResponse
    {
        public List<LoanClosureProperties> loanClosureData { get; set; }
    }
    public class LoanClosureApprovalResponse : BaseResponse
    {

        public string outputMessage { get; set; }
    }
    public class LoanClosureApprovalGetResponse : BaseResponse
    {
        public List<CollRequestDataProperties> collReqDataList { get; set; }
    }
}
