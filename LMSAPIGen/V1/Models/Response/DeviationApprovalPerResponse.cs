using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class DeviationApprovalPerResponse : BaseResponse
    {
        public List<UserDataProperties> userList { get; set; }
        public List<RoleProperties> roleList { get; set; }

        public List<DeviationApprovalPerProperties> deviationList { get; set; }

        public List<DeviationApprovalDtlProperties> devEmpList { get; set; }
        public List<DeviationApprovalDtlProperties> devRoleList { get; set; }
    }
}
