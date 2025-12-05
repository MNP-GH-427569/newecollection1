using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MongoDB.Bson;
using Newtonsoft.Json;

namespace LMSAPI.V1.Models.Properties
{
    public class ReschedulingProperties
    {
        [JsonProperty("OUTPUTSTRING")]
        public string OUTPUT_STRING { get; set; }
       
       
      
    }

    public class ReschedulingDocumentProperties
    {
        public ObjectId Id { get; set; }
        public int DocumentNo { get; set; }
        public int ApplicationId { get; set; }
        public string Extension { get; set; }
        public byte[] Data { get; set; }
    }
    public class CustLoanProperties
    {
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("LoanId")]
        public string LOAN_ID { get; set; }

        [JsonProperty("CustomerID")]
        public string CUSTOMER_ID { get; set; }

        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }
        [JsonProperty("PrimaryPhone")]
        public string PRIMARY_PHONE { get; set; }
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }
        [JsonProperty("LoanDate")]
        public DateTime LOAN_DATE { get; set; }
        [JsonProperty("Classification")]
        public string CLASSIFICATION { get; set; }
        [JsonProperty("BranchName")]
        public string BRANCH_NAME { get; set; }
        [JsonProperty("Tenure")]
        public decimal TENURE { get; set; }
        [JsonProperty("InterestRate")]
        public decimal INTEREST_RATE { get; set; }
        [JsonProperty("ApplicationId")]
        public string application_id { get; set; }
        public decimal Net_Outstanding { get; set; }
        public string Maturity_Date { get; set; }
        [JsonProperty("LoanStatus")]
        public string LoanStatus { get; set; }
        public decimal DISBURSED_AMOUNT { get; set; }
    }

    public class CustRescheduleLoanProperties
    {
        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }
        [JsonProperty("LoanDate")]
        public string LOAN_DATE { get; set; }
        [JsonProperty("Tenure")]
        public decimal TENURE { get; set; }
        [JsonProperty("InterestRate")]
        public decimal INTEREST_RATE { get; set; }
        [JsonProperty("Net")]
        public decimal NET { get; set; }
        [JsonProperty("MaturityDate")]
        public string MATURITY_DATE { get; set; }
        [JsonProperty("RescheduleMode")]
        public int RESCHEDULE_MODE { get; set; }
        [JsonProperty("ProposedTenure")]
        public decimal PROPOSED_TENURE { get; set; }
        [JsonProperty("PROPOSEDROI")]
        public decimal PROPOSED_ROI { get; set; }
        [JsonProperty("PROPOSEDEMI")]
        public decimal PROPOSED_EMI { get; set; }

        [JsonProperty("EMI_DATE")]
        public string emi_date { get; set; }
        public decimal outstanding { get; set; }
        [JsonProperty("REMARKS")]
        public string remarks { get; set; }
        public string frequency { get; set; }
        public string due_date { get; set; }
        public decimal ANCHOR_RATE { get; set; }
        public string anchor_type { get; set; }
        public string rate_type { get; set; }
        public int installment_amount { get; set; }
        public byte[] ATTACHEMENT { get; set; }
        public string attachement_Ext { get; set; }
        public string attachement_type { get; set; }
        public string attachementName { get; set; }
        public string TRANSACTION_DATE { get; set; }
        public string RESCHEDULING_EFFECTIVE_DATE { get; set; }
        public string ADDITIONAL_CHARGES { get; set; }
        public string TREATMENT_DETAILS { get; set; }
        public string REASON { get; set; }
        public string VALUE_DATE { get; set; }
        public string INSTALLMENT_PLAN { get; set; }
        public string REQUESTED_BY { get; set; }
        public string REQUESTED_NAME { get; set; }
        public string REQUESTED_ON { get; set; }
        public string proposed { get; set; }
        public int document_id { get; set; }

    }

    public class getRescheduledetailsForEntryProperties
    {
        public string loan_id { get; set; }
        public string frequency { get; set; }
        public string due_date { get; set; }
        public string anchor_type { get; set; }
        public string rate_type { get; set; } 
        public string installment_amount { get; set; }
    }

    public class getReschedulecancelForEntryProperties
    {
        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }
        [JsonProperty("LoanDate")]
        public string LOAN_DATE { get; set; }
        [JsonProperty("Tenure")]
        public decimal TENURE { get; set; }
        [JsonProperty("InterestRate")]
        public decimal INTEREST_RATE { get; set; }
        [JsonProperty("Net")]
        public decimal NET { get; set; }
        [JsonProperty("MaturityDate")]
        public string MATURITY_DATE { get; set; }
        [JsonProperty("RescheduleMode")]
        public int RESCHEDULE_MODE { get; set; }
        [JsonProperty("ProposedTenure")]
        public decimal PROPOSED_TENURE { get; set; }
        [JsonProperty("PROPOSEDROI")]
        public decimal PROPOSED_ROI { get; set; }
        [JsonProperty("PROPOSEDEMI")]
        public decimal PROPOSED_EMI { get; set; }

        [JsonProperty("EMI_DATE")]
        public string emi_date { get; set; }
        public string outstanding { get; set; }
        [JsonProperty("REMARKS")]
        public string remarks { get; set; }
        public string frequency { get; set; }
        public string due_date { get; set; }
        public string ANCHOR_RATE { get; set; }
        public string anchor_type { get; set; }
        public string rate_type { get; set; }
        public string installment_amount { get; set; }
        public byte[] ATTACHEMENT { get; set; }
        public string attachement_Ext { get; set; }
        public string attachement_type { get; set; }
        public string attachementName { get; set; }
        public string TRANSACTION_DATE { get; set; }
        public string RESCHEDULING_EFFECTIVE_DATE { get; set; }
        public string ADDITIONAL_CHARGES { get; set; }
        public string TREATMENT_DETAILS { get; set; }
        public string REASON { get; set; }
        public string VALUE_DATE { get; set; }
        public string INSTALLMENT_PLAN { get; set; }
        public string REQUESTED_BY { get; set; }
        public string REQUESTED_NAME { get; set; }
        public string REQUESTED_ON { get; set; }
        public string proposed { get; set; }
        public string RESCHEDULING_ID { get; set; }
        public int document_id { get; set; }

    }

    public class getEmiReschedulecancelForEntryProperties
    {
        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }
        [JsonProperty("LoanDate")]
        public string LOAN_DATE { get; set; }
        [JsonProperty("Tenure")]
        public decimal TENURE { get; set; }
        [JsonProperty("InterestRate")]
        public decimal INTEREST_RATE { get; set; }
        [JsonProperty("Net")]
        public decimal NET { get; set; }
        [JsonProperty("MaturityDate")]
        public string MATURITY_DATE { get; set; }
        [JsonProperty("RescheduleMode")]
        public int RESCHEDULE_MODE { get; set; }
        [JsonProperty("ProposedTenure")]
        public decimal PROPOSED_TENURE { get; set; }
        [JsonProperty("PROPOSEDROI")]
        public decimal PROPOSED_ROI { get; set; }
        [JsonProperty("PROPOSEDEMI")]
        public decimal PROPOSED_EMI { get; set; }

        [JsonProperty("EMI_DATE")]
        public string emi_date { get; set; }
        public string outstanding { get; set; }
        [JsonProperty("REMARKS")]
        public string remarks { get; set; }
        public string frequency { get; set; }
        public string due_date { get; set; }
        public string ANCHOR_RATE { get; set; }
        public string anchor_type { get; set; }
        public string rate_type { get; set; }
        public string installment_amount { get; set; }
        public byte[] ATTACHEMENT { get; set; }
        public string attachement_Ext { get; set; }
        public string attachement_type { get; set; }
        public string attachementName { get; set; }
        public string TRANSACTION_DATE { get; set; }
        public string RESCHEDULING_EFFECTIVE_DATE { get; set; }
        public string ADDITIONAL_CHARGES { get; set; }
        public string TREATMENT_DETAILS { get; set; }
        public string REASON { get; set; }
        public string VALUE_DATE { get; set; }
        public string INSTALLMENT_PLAN { get; set; }
        public string REQUESTED_BY { get; set; }
        public string REQUESTED_NAME { get; set; }
        public string REQUESTED_ON { get; set; }
        public string proposed { get; set; }
        public string RESCHEDULING_ID { get; set; }
        public int document_id { get; set; }

    }

    public class getROIReschedulecancelForEntryProperties
    {
        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }
        [JsonProperty("LoanDate")]
        public string LOAN_DATE { get; set; }
        [JsonProperty("Tenure")]
        public decimal TENURE { get; set; }
        [JsonProperty("InterestRate")]
        public decimal INTEREST_RATE { get; set; }
        [JsonProperty("Net")]
        public decimal NET { get; set; }
        [JsonProperty("MaturityDate")]
        public string MATURITY_DATE { get; set; }
        [JsonProperty("RescheduleMode")]
        public int RESCHEDULE_MODE { get; set; }
        [JsonProperty("ProposedTenure")]
        public decimal PROPOSED_TENURE { get; set; }
        [JsonProperty("PROPOSEDROI")]
        public decimal PROPOSED_ROI { get; set; }
        [JsonProperty("PROPOSEDEMI")]
        public decimal PROPOSED_EMI { get; set; }

        [JsonProperty("EMI_DATE")]
        public string emi_date { get; set; }
        public string outstanding { get; set; }
        [JsonProperty("REMARKS")]
        public string remarks { get; set; }
        public string frequency { get; set; }
        public string due_date { get; set; }
        public string ANCHOR_RATE { get; set; }
        public string anchor_type { get; set; }
        public string rate_type { get; set; }
        public string installment_amount { get; set; }
        public byte[] ATTACHEMENT { get; set; }
        public string attachement_Ext { get; set; }
        public string attachement_type { get; set; }
        public string attachementName { get; set; }
        public string TRANSACTION_DATE { get; set; }
        public string RESCHEDULING_EFFECTIVE_DATE { get; set; }
        public string ADDITIONAL_CHARGES { get; set; }
        public string TREATMENT_DETAILS { get; set; }
        public string REASON { get; set; }
        public string VALUE_DATE { get; set; }
        public string INSTALLMENT_PLAN { get; set; }
        public string REQUESTED_BY { get; set; }
        public string REQUESTED_NAME { get; set; }
        public string REQUESTED_ON { get; set; }
        public string proposed { get; set; }
        public string RESCHEDULING_ID { get; set; }
        public int document_id { get; set; }

    }
    public class getEmiRescheduledetailsForEntryProperties
    {
        public string loan_id { get; set; }
        public string frequency { get; set; }
        public string due_date { get; set; }
        public string anchor_type { get; set; }
        public string rate_type { get; set; }
        public string installment_amount { get; set; }
    }
    public class getROIRescheduledetailsForEntryProperties
    {
        public string loan_id { get; set; }
        public string frequency { get; set; }
        public string due_date { get; set; }
        public string anchor_type { get; set; }
        public string rate_type { get; set; }
        public string installment_amount { get; set; }
    }


}
