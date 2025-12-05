using System;
using System.Collections.Generic;
using LMSAPI.V1.Models.Properties;
using APIBaseClassLibrary.V1.Models.Response;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Response
{
    public class RequestClosureResponse : BaseResponse
    {
        public List<RequestClosureProperties> ClosureList;
    }
}
