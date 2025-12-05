using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
namespace LMSAPI.V1.Models.Response
{
    public class ProposalInternalScoreResponse:BaseResponse
    {

    }
    public class GetInternalScoreResponse:BaseResponse
    {
       public List<GetInternalScoreProperties> scoreProperties { get; set; }
    }
}
