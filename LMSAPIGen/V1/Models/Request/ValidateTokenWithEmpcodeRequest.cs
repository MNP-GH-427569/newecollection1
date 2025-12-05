using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class ValidateTokenWithEmpcodeRequest
    {
        public string userContextObj { get; set; }
        public string empCode { get; set; }
    }
}
