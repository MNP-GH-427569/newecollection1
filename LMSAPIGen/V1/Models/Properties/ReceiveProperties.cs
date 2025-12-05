using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class ReceiveProperties
    {
        public string loanid { get; set; }
        public int userid { get; set; }

        public string enterby { get; set; }

        public string enterby_remarks { get; set; }

        public string entered_date { get; set; }


        public byte[] attachment { get; set; }

        public string attachment_extention { get; set; }

        public string request_id { get; set; }

        public string inputcnt { get; set; }
    }
}
