using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class UserMasterResponse : BaseResponse
    {
        public List<UserMasterProperties> userList { get; set; }
        public List<RoleProperties> roleList { get; set; }

        public List<UserRoleProperties> userroleList { get; set; }     
        public List<CommonMasterProperties> statusList { get; set; }

        public List<UserCategoryProperties> CategoryList { get; set; }
        public List<CategoryDetailsProperties> categorydetails { get; set; }
      //  public UseridProperties userids { get; set; }
    }
    public class UserMasterResponse1 : BaseResponse
    {
        public UseridProperties userids;
    }

}
