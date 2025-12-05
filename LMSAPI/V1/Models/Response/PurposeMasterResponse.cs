using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;

namespace LMSAPI.V1.Models.Response
{
    public class PurposeMasterResponse : BaseResponse
    {
        public int PURPOSE_ID { get; set; }
        public List<PurposeMasterProperties> purposeList { get; set; }
        public List<PurposeDtlsProperties> purposeDtlsList { get; set; }
        public List<CommonMasterProperties> statusList { get; set; }
    }
}
