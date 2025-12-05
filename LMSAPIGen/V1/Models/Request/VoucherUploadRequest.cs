using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class VoucherUploadRequest
    {
    }
    public class VoucherUploadReqRequest
    {
        public int firmid { get; set; }
        public int branchid { get; set; }
        public int userId { get; set; }
        public string excelName { get; set; }
        public List<VoucherBulkUpload> voucher_bulk { get; set; }
    }

    public class VoucherBulkUpload
    {
        //public int excel_id { get; set; }
        public string loan_id { get; set; }
        public int account_no { get; set; }
        public decimal debit_amount { get; set; }
        public decimal credit_amount { get; set; }
        public string value_dt { get; set; }
        public string descr { get; set; }
        public string voucher_id { get; set; }
        public string remarks { get; set; }
        public int SUB_ACCOUNT_NO { get; set; }
        public string SUB_DESC { get; set; }
        public string SUB_TYPE { get; set; }
        public decimal SUB_AMOUNT { get; set; }
    }
}
