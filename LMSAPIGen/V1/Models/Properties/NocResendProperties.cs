using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class NocResendProperties
    {
        public string loan_id { get; set; }
        public string customer_id { get; set; }
        public string customer_name { get; set; }
        public int loan_amount { get; set; }
        public DateTime cls_dt { get; set; }
        public string branch_name { get; set; }
        public string state_name { get; set; }
        public DateTime noc_date { get; set; }
        public DateTime dispatched_date { get; set; }
        public string courier_agency_name { get; set; }
        public string pod_number { get; set; }
        public string address_type { get; set; }
        public string customer_address { get; set; }
        public string remarks { get; set; }
        public string status { get; set; }
        public string returned_date { get; set; }
        public string reason { get; set; }
        public string MOBILE_PHONE { get; set; }

    }
}
