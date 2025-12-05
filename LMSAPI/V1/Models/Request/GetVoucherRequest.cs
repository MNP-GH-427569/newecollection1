using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Request
{
    public class GetVoucherRequest
    {
       
        

        [JsonProperty("Transid")]
        public int trans_id { get; set; }

        [JsonProperty("loanid")]
        public string loan_no { get; set; }
    }
}
