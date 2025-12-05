using APIBaseClassLibrary.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class KnockOffGetResponse : BaseResponse
    {
        public List<KnockOffGetProperties> KonockOffList { get; set; }
    }
    public class KnockOffGetProperties
    {
        public string Req_ID { get; set; }
        public string loanid_from { get; set; }
        public string loan_Date1 { get; set; }
        public string loan_amount1 { get; set; }
        public string loanid_to { get; set; }
        public string loan_date2 { get; set; }
        public string loan_amount2 { get; set; }
        public string knockoff_amount { get; set; }
        public string cust_id { get; set; }
        public string name { get; set; }
        public string requested_date { get; set; }
        public string REQUESTED_BY { get; set; }
        public string REQUESTED_NAME { get; set; }
        public int reason_id { get; set; }
    }
}
