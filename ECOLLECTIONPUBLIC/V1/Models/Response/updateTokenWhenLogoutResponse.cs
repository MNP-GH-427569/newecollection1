using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ECOLLECTIONPUBLIC.Models.Response
{
    public class updateTokenWhenLogoutResponse
    {
        public updateTokenWhenLogoutResponse()
        {
            isDataAvailable = false;
        }
        public string message { get; set; }
        public bool isDataAvailable { get; set; }
        public int flag { get; set; }
    }
}
