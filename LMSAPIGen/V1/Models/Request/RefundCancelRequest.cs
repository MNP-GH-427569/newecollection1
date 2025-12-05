using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class RefundCancelRequest
    {
        public int Firm_ID { get; set; }
        public int Branch_ID { get; set; }
        public int Product_ID { get; set; }
        public string LoanId { get; set; }
        public decimal Refund_Amount { get; set; }
        public int Refund_Id { get; set; }
        public int Paymentmode { get; set; }
        public string Remarks { get; set; }
        public string EnterBy { get; set; }
        public int Customer_BankId { get; set; }
        public string Customer_Acc_No { get; set; }
        public string Utr_No { get; set; }
        public string attachement { get; set; }
        public string attachement_Ext { get; set; }
        public string attachement_type { get; set; }
        public string attachementName { get; set; }
    }
    public class GetLoanDetailsForRefundCancelRequest
    {
        public string loanno { get; set; }
        public string flag { get; set; }
        public string refundid { get; set; }
    }
    public class GetLoansForRefundCancelApprovalRequest
    {
        public string loanno { get; set; }
        public String flag { get; set; }
        public string reqcancelid { get; set; }
    }
    public class RefundCancelApprovalRequest
    {
        public int Firm_ID { get; set; }
        public string LoanId { get; set; }
        public int Refund_Id { get; set; }
        public int Request_Id { get; set; }
        public string EnterBy { get; set; }
        public int flag { get; set; }
        public string Remarks { get; set; }
    }
}
