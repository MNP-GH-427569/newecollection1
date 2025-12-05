using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class VoucherUploadProperties
    {
        public string loan_id { get; set; }
        public int account_no { get; set; }
        public string type { get; set; }
        public decimal amount { get; set; }
        public string pay_mode { get; set; }
        public DateTime value_dt { get; set; }
        public string descr { get; set; }
        public string user_id { get; set; }
        public string narration { get; set; }
        public int status { get; set; }
        public DateTime entered_date { get; set; }
        public string remarks { get; set; }
        public string voucher_id { get; set; }
        public string exception_remarks { get; set; }
        public int SUB_ACCOUNT_NO { get; set; }
        public string SUB_DESC { get; set; }
        public string SUB_TYPE { get; set; }
        public decimal SUB_AMOUNT { get; set; }
    }
}
