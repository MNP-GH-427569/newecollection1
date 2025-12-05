namespace ECOLLECTIONPUBLIC.V1.Models.Request
{
    public class LoanIdRequest
    {
        public string loan_id {  get; set; }
    }

    public class InsertCollectionRequest
    {
        public string loan_id { get; set; }
        public string Remitter_acc_no { get; set; }
        public string Remitter_acc_name { get; set; }
        public string ifsc_code { get; set; }
        public string UTR { get; set; }
        public decimal Txn_amnt { get; set; }
        public string Req_dt_time { get; set; }
        public string Pmode { get; set; }
        public string Tran_id { get; set; }
        public string receipt_no { get; set; }
    }
}
