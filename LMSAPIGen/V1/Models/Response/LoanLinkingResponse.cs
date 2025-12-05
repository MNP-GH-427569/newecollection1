using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class LoanLinkingResponse : BaseResponse
    {
        public string outputMessage { get; set; }
    }
    public class GetLoanLinkingResponse : BaseResponse
    {
        public List<GetLinkedProperties> List;
    }
    public class GetLinkedResponse : BaseResponse
    {
        public List<GetLinkedProperties> List;
    }
    public class DelinkResponse : BaseResponse
    {
        public List<DelinkProperties> List;
    }
}
