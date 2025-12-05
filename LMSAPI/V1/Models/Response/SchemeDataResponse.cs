using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
namespace LMSAPI.V1.Models.Response
{
    public class SchemeDataResponse : BaseResponse
    {
        public List<SchemeDataProperties> schemeDataList { get; set; }
        public List<SchemePolicyDataProperties> schemePolicyDataList { get; set; }
        public List<SchemeChargeProperties> schemeChargesList { get; set; }
    }
}
