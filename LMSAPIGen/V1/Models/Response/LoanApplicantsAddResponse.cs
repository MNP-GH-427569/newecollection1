using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Response
{
    public class LoanApplicantsAddResponse:BaseResponse
    {
        [JsonProperty("LOANAMOUNT")]
        public decimal loanAmount { get; set; }

        [JsonProperty("CUSTOMERCOUNT")]
        public decimal custcount { get; set; }
    }
}
