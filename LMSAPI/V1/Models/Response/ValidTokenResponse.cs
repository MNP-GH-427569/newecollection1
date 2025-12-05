using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Response
{
    public class ValidTokenResponse
    {
        public ValidTokenResponse()
        {
            isDataAvailable = false;
        }
        public bool isDataAvailable { get; set; }
        public int flag { get; set; }
    }

    public class TokenData
    {
        public DateTime ENDTIME { get; set; }

        public DateTime TOKENUPDATETIME { get; set; }
    }
}
