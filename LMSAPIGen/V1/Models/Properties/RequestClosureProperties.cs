using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class RequestClosureProperties
    {
        public string loan_id { get; set; }
        public string request_date { get; set; }
        public string ACTUAL_REQUEST_DATE { get; set; }
        public string EXPECTED_REQUEST_DATE { get; set; }
        public string customer_name { get; set; }

        public string customer_id { get; set; }
        public string requesttype { get; set; }
        public string subtype { get; set; }
    }
}
