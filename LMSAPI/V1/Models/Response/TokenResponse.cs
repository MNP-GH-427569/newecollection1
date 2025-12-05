using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Response
{
    public class TokenResponse
    {
        public bool isValidToken { get; set; }
        public string message { get; set; }
    }
}
