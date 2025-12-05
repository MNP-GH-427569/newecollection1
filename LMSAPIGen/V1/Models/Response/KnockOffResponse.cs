using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class KnockOffResponse : BaseResponse

    {
        public decimal amount { get; set; }

    }
    public class LoanKnockOffPayableResponse : BaseResponse
    {
        public decimal amount { get; set; }
        public List<KnowOffPayableProperties> knockOffPayablesList;
    }
    public class LoanKnockOffReceivableResponse : BaseResponse
    {
        public List<KnowOffReceivableProperties> knockOffReceivablesList;

    }
}
