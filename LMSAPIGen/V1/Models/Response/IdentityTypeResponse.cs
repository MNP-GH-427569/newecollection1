using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
namespace LMSAPIGen.V1.Models.Response
{
    public class IdentityTypeResponse : BaseResponse
    {
        public List<IdentityTypeProperties> identityList { get; set; }  
        public List<CommonMasterProperties> statusList { get; set; }
        public List<CommonMasterProperties> datatypeList { get; set; }
        public List<CommonMasterProperties> usedForList { get; set; }
    }
    public class IdentityTypeDetailResponse : BaseResponse
    {
        public List<IdentityTypeDetailProperties> identityTypeDetailList { get; set; }
    }
}
