using APIBaseClassLibrary.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace ECOLLECTIONPUBLIC.V1.Models.Response
{
    public class LoginCollectionResponse : BaseResponse
    {

        

        public LoginStatus loginStatus { get; set; }
        public string firmID { get; set; }
        public string productID { get; set; }
        public string branchID { get; set; }
        public string firmName { get; set; }
        public string employeeName { get; set; }
        public string branchName { get; set; }
        public string token { get; set; }
        public string loginKey { get; set; }
        public string empCode { get; set; }
        // public List<LoginCollectionProperties> logincollectionList { get; set; }

    }
}

