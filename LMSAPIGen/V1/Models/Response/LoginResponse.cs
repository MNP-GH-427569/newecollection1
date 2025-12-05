using APIBaseClassLibrary.V1.Models.Response;
using static GlobalValues.GlobalVariables;
using LMSAPIGen.V1.Models.Properties;
using System.Collections.Generic;
namespace LMSAPIGen.V1.Models.Response
{
    public class LoginResponse : BaseResponse
    {

        public LoginResponse()
        {
           
        }
        public LoginStatus loginStatus { get; set; }
        public int firmID { get; set; }
        public int productID { get; set; }
        public int branchID { get; set; }
        public string firmName { get; set; }        
        public string employeeName { get; set; }       
        public string branchName { get; set; }       
        public string token { get; set; }       
        public string loginKey { get; set; }
        public string empCode { get; set; }
        public List<RoleFunctionProperties> rolefunctionList { get; set; }
    }
}
