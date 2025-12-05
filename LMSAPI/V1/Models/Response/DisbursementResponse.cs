using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Response
{
    public class DisbursementResponse
    {
       
    }
    public class DisbursementPDDResponse : BaseResponse
    {
        public int flag { get; set; }
    }

    public class GetDivisionResponse : BaseResponse
    {
        public List<DivisionList> DivisionList { get; set; }

    }
}
