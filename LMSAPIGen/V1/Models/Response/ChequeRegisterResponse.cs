using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class ChequeRegisterResponse : BaseResponse
    {
        public List<ChequeRegisterProperties> chequeRegister { get; set; }
    }
    public class ChequeUpadateResponse: BaseResponse

    {

    }
}
