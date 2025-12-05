using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.Models.Response
{
    public class CVLoginResponse:BaseResponse
    {
        public CVLoginResponse()
        {
           
        }
        public List<CVRoleFunctionProperties> rolefunctionList { get; set; }
        public List<CVUserRoles> userRoles { get; set; }
        public LoginStatus loginStatus { get; set; }
        public int firmID { get; set; }
        public int productID { get; set; }
        public int branchID { get; set; }
        public int stateID { get; set; }
        public string firmName { get; set; }
        public string employeeName { get; set; }
        public string branchName { get; set; }
        public string token { get; set; }
        public string loginKey { get; set; }
        public string empCode { get; set; }
        public bool IsDataAvailable { get; set; }
        public string message { get; set; }
    }
    public class CVLoginBranchResponse
    {
        public List<CVLoginBranchProperties> BranchList { get; set; }
        public bool IsDataAvailable { get; set; }
        public string message { get; set; }
        public string msg { get; set; }
        public string errorStatus { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }

        public List<CVRoleFunctionProperties> rolefunctionList { get; set; }
    }
}
