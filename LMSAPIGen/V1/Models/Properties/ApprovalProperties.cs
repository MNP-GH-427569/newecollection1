using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class ApprovalProperties
    {

        public string Loan_Id { get; set; }
        public string CUSTOMER_ID { get; set; }

        public string CUSTOMER_NAME { get; set; }

        public string LOAN_DATE { get; set; }
        public string LOAN_AMOUNT { get; set; }

        public string nO_OF_INSTALLMENT_PAID { get; set; }
        public string CURRENT_DUE { get; set; }
        public string duE_DATE { get; set; }
        public string REPAYMENT_FREQUENCY { get; set; }
        public string INSTALLMENT_AMOUNT { get; set; }
        public string PRODUCT_NAME { get; set; }
        public string SCHEME_NAME { get; set; }
        public string MMR_AMOUNT { get; set; }
        public string emi_type { get; set; }
        public string EFFECTIVE_DATE { get; set; }
        public string TREATMENT_DETAILS { get; set; }
        public string ADDITIONAL_CHARGES { get; set; }
        public string REASON { get; set; }
        public string REMARKS { get; set; }
        public string TRANSACTION_DATE { get; set; }
        public byte[] APPROVAL_ATTACHMENT { get; set; }
        public string REQUESTED_BY { get; set; }
        public string REQUESTED_DATE { get; set; }
        public string APPROVE_REJECT_REMARKS { get; set; }
        public string RESCHEDULE_ID { get; set; }


    }
    public class InstallmentGBMakerGetProperties
    {
        public string loan_id { get; set; }
        public string receipt_date { get; set; }

        public string receipt_number { get; set; }

        public decimal collection_amount { get; set; }
        public int instrument_id { get; set; }

        public string instrument_reference_no { get; set; }
        public string instrument_date { get; set; }
        public int paid_by { get; set; }
        public string installment_remarks { get; set; }
        public string installment_purpose { get; set; }
        public int subaccount_no { get; set; }
        public string enter_by { get; set; }
        public string entered_date { get; set; }
        public decimal actual_mmr { get; set; }
        public decimal balance_mmr { get; set; }
        public int ledger_id { get; set; }
        public string value_date { get; set; }
        public int branch_id { get; set; }
        public int product_id { get; set; }
    }
}
