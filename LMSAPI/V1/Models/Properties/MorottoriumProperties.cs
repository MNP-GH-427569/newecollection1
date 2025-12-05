using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MongoDB.Bson;
using Newtonsoft.Json;
namespace LMSAPI.V1.Models.Properties
{
    public class MorottoriumProperties
    {


        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("LoanId")]
        public string LOAN_ID { get; set; }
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
        [JsonProperty("MorotoriumTo")]
        public string MOROTORIUM_TO { get; set; }
        [JsonProperty("MorotoriumFrom")]
        public string MOROTORIUM_FROM { get; set; }
        [JsonProperty("Reason")]
        public string REASON { get; set; }
    }
    public class MorotoriumDetailsProperties
    {
        public string BRANCH_ID { get; set; }

        public string LOAN_ID { get; set; }

        public string CUSTOMER_NAME { get; set; }

        public string PRIMARY_PHONE { get; set; }

        public string LOAN_AMOUNT { get; set; }

        public string LOAN_DATE { get; set; }

        public string CLASSIFICATION { get; set; }

        public string BRANCH_NAME { get; set; }

        public string MOROTORIUM_TO { get; set; }

        public string MOROTORIUM_FROM { get; set; }
        public string MOROTORIUM_DAYS { get; set; }

        public string REASON { get; set; }
        //additional addings
        public string DEBTORS_BALANCE { get; set; }

        public string CHARGES_PENDING { get; set; }

        public string ADVANCE_AMOUNT { get; set; }

        public string NUMBEROF_DUES { get; set; }

        public string NET_DUES { get; set; }

       
    }

    public class getMorottoriumDataforEntryPrperties
    {
        public string INSTALLMENT_PLAN { get; set; }
        public string transaction_date { get; set; }
        public string loan_reschedulingdate { get; set; }
        public string frequency { get; set; }
        public string installment_amount { get; set; }
        public string CustName { get; set; }
    }
    public class getMorottoriumDataforApprovalPrperties
    {
      public string  loan_id                   {get;set;} 
      public int  product_id                {get;set;}  
      public int  firm_id                   {get;set;}
      public int  branch_id                 {get;set;}
      public string  loan_date                 {get;set;}
      public string  transaction_date          {get;set;}
      public string  rescheduling_effective_date  {get;set;}
      public string  customer_id               {get;set;}
      public string  customer_name             {get;set;}
      public string  INSTALLMENT_PLAN          {get;set;}
      public string  FREQUENCY                 {get;set;}
      public string  TREATMENT_TYPE            {get;set;}
      public int  NO_OF_INSTALLMENTS        {get;set;}
      public decimal  ADDITIONAL_CHARGES        {get;set;}
      public string  TREATMENT_DETAILS         {get;set;}
      public decimal  INSTALLMENT_AMOUNT        {get;set;}
      public string  REASON_CODE               {get;set;}
      public string  MOROTTORIUM_ID            {get;set;}
      public byte[] ATTACHEMENT { get; set; }
      public string attachement_Ext { get; set; }
      public string attachement_type { get; set; }
      public string attachementName { get; set; }
      public string REQUESTED_BY { get; set; }
      public string REQUESTED_NAME { get; set; }
        public string REQUESTED_ON { get; set; }
        public int document_id { get; set; }

    }

    public class MorottoriumDocumentProperties
    {
        public ObjectId Id { get; set; }
        public int DocumentNo { get; set; }
        public int ApplicationId { get; set; }
        public string Extension { get; set; }
        public byte[] Data { get; set; }
    }

}
