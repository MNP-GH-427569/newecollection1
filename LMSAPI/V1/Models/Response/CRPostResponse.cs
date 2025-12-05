using System;
using System.Collections.Generic;
using APIBaseClassLibrary.V1.Models.Response;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Response
{
    public class CRPostResponse : BaseResponse
    {
        public string outputMessage { get; set; }
        public string outputFlag { get; set; }
    }
}
