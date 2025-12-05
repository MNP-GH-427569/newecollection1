using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
namespace LMSAPIGen.V1.Models.Response
{
    public class AreaMasterResponse : BaseResponse
    {
        public List<AreaMasterProperties> areaList { get; set; }
        public List<AreaDetailProperties> areaDtlList { get; set; }          
        public List<CommonMasterProperties> statusList { get; set; }
     
    }
}
