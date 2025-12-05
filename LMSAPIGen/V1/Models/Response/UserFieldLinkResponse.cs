using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class UserFieldLinkResponse : BaseResponse
    {
        public List<UserDataProperties> userList { get; set; }
        public List<RoleProperties> roleList { get; set; }

        public List<FunctionProperties> functionList { get; set; }
        public List<FunctionEventProperties> functionEventList { get; set; }
        public List<FieldProperties> functionFieldList { get; set; }
        public List<RangeDetailsProperties> rangeList { get; set; }

        public List<UserFieldLinkProperties> userFieldLinkList { get; set; }

        public List<UserFieldLinkDtlProperties> userLinkEmpList { get; set; }
        public List<UserFieldLinkDtlProperties> userLinkRoleList { get; set; }
    }
}
