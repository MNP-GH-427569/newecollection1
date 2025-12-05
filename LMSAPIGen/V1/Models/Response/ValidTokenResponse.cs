using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;

namespace LMSAPIGen.V1.Models.Response
{
    public class ValidTokenResponse: BaseResponse
    {
        public ValidTokenResponse()
        {
            isDataAvailable = false;
        }
        public bool isDataAvailable { get; set; }
        public int flag { get; set; }
    }
}
