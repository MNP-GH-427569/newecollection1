using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
namespace LMSAPIGen.V1.Models.Response
{
    public class RoleFunctionResponse : BaseResponse
    {      
        public List<RoleProperties> roleList { get; set; }
        public List<FunctionProperties> functionList { get; set; }
        public List<CommonMasterProperties> statusList { get; set; }
        public List<RoleProperties> roleFnList { get; set; }
        public List<TabProperties> tabList { get; set; }
        public List<ReportSectionProperties> sectionList { get; set; }
    }
}
