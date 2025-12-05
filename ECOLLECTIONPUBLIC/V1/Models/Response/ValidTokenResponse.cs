using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;

namespace ECOLLECTIONPUBLIC.Models.Response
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
