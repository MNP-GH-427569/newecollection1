using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Response
{
    public class ChequeResponse: BaseResponse
    {

    }
    public class GetPDCByStatusResponse:BaseResponse
    {
        public List<PDCDataProperties> pdcDataList { get; set; }
    }
}
