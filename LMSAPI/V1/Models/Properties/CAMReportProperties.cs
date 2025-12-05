using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPIGen.V1.Utilities;
using Newtonsoft.Json;

namespace LMSAPI.V1.Models.Properties
{
    public class CAMReportProperties
    {

    }
    public class LoanTrackDtlProperties
    {
        [JsonProperty("AccountNo")]
        public string ACCOUNT_NO { get; set; }

        [JsonProperty("ApplicantName")]
        public string APPLICANT_NAME { get; set; }

        [JsonProperty("BankName")]
        public string BANK_NAME { get; set; }

        [JsonProperty("LoanAmount")]
        public decimal Loan_Amt { get; set; }

        [JsonProperty("Product")]
        public string PRODUCT { get; set; }

        [JsonProperty("Tenure")]
        public decimal Tenure { get; set; }

        [JsonProperty("EMI")]
        public decimal EMI { get; set; }

        [JsonConverter(typeof(DateFormatConverter), "dd/MM/yyyy")]
        [JsonProperty("LoanStartDt")]
        public DateTime LOAN_Start_Date { get; set; }

        [JsonProperty("Balance")]
        public decimal Curr_Balance { get; set; }

        [JsonProperty("EMIPaid")]
        public decimal EMI_PAID { get; set; }

        [JsonProperty("BounceDetails")]
        public string BOUNCE_DTLS { get; set; }

        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
    }
    public class NetWorthDtlProperties
    {
        [JsonProperty("CustomerID")]
        public string Customer_ID { get; set; }

        [JsonProperty("ParticularID")]
        public int PART_ID { get; set; }

        [JsonProperty("Particular")]
        public string PARTICULAR { get; set; }

        [JsonProperty("Others")]
        public string OTHERS { get; set; }

        [JsonProperty("Type")]
        public string TYPE { get; set; }

        [JsonProperty("Amount")]
        public decimal Worth_Amount { get; set; }

        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }

        [JsonProperty("Remarks")]
        public string REMARKS { get; set; }
    }
    public class LegalDtlProperties
    {
        [JsonProperty("OpinionBy")]
        public string Opinion_By { get; set; }

        [JsonProperty("CompliedBy")]
        public string Comp_ornot { get; set; }

        [JsonProperty("Deviation")]
        public string Deviation { get; set; }

        [JsonProperty("DeviationReason")]
        public string Dev_Reason { get; set; }

        [JsonProperty("Remarks")]
        public string othr_comment { get; set; }

        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
    }

    public class CollSecDtlProperties
    {
        [JsonProperty("PropAddr")]
        public string Prop_Addr { get; set; }

        [JsonProperty("PropType")]
        public string Prop_Type { get; set; }

        [JsonProperty("Extent")]
        public string Extent { get; set; }

        [JsonProperty("DistressVal")]
        public decimal Distress_Val { get; set; }

        [JsonProperty("PropOwner")]
        public string Prop_Owner { get; set; }

        [JsonProperty("RelationID")]
        public int REL_ID { get; set; }

        [JsonProperty("LTV")]
        public decimal LTV { get; set; }

        [JsonProperty("Remarks")]
        public string Remarks { get; set; }

        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
    }

    public class BusiProfileProperties
    {
        [JsonProperty("CustomerID")]
        public string CUSTOMER_ID { get; set; }

        [JsonProperty("BUSI_NAME")]
        public string BUSI_NAME { get; set; }
        [JsonProperty("OWNERSTATUS")]
        public string OWNER_STATUS { get; set; }

        [JsonProperty("SharePer")]
        public decimal SHARE_PER { get; set; }

        [JsonProperty("AvgSales")]
        public decimal AVG_SALES { get; set; }

        [JsonProperty("Margin")]
        public decimal MARGIN { get; set; }

        [JsonProperty("StockVal")]
        public decimal STOCK_VAL { get; set; }

        [JsonProperty("PurFrom")]
        public string PUR_FROM { get; set; }

        [JsonProperty("PurFreq")]
        public decimal PUR_FREQ { get; set; }

        [JsonProperty("NoOfEmp")]
        public int NO_EMP { get; set; }

        [JsonProperty("ClientDtl")]
        public string CLIENT_DTL { get; set; }

        [JsonProperty("Remarks")]
        public string Remarks { get; set; }

        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        public string type { get; set; }
    }
    public class ITRIncomeProperties
    {
        [JsonProperty("IncomeID")]
        public int INCOME_ID { get; set; }

        [JsonProperty("Income")]
        public string INCOME { get; set; }

        [JsonProperty("IncomeAmount")]
        public decimal INCOME_AMOUNT { get; set; }
    }
    public class ITRProperties
    {
        [JsonProperty("AY")]
        public string AY { get; set; }

        [JsonConverter(typeof(DateFormatConverter), "dd/MM/yyyy")]
        [JsonProperty("ITRFilingDt")]
        public DateTime DT_ITR_FILING { get; set; }

        [JsonProperty("TotIncome")]
        public decimal Total_Income { get; set; }

        [JsonProperty("TaxSavings")]
        public decimal Tax_Savings { get; set; }

        [JsonProperty("TaxTotalInc")]
        public decimal Tax_TotIncome { get; set; }

        [JsonProperty("TaxAdvance")]
        public decimal Tax_Advance { get; set; }

        [JsonProperty("TDS")]
        public decimal TDS { get; set; }

        [JsonProperty("Challan")]
        public decimal Challan { get; set; }

        [JsonProperty("GrossRevenue")]
        public decimal Sales_Reven { get; set; }

        [JsonProperty("NetProfit")]
        public decimal Net_Profit { get; set; }

        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
    }
    public class FinancialDataMonthProperties
    {
        [JsonProperty("Month")]
        public string Month { get; set; }

        [JsonProperty("Year")]
        public string Year { get; set; }

        [JsonProperty("TurnOverGST")]
        public decimal TURNOVER_GST { get; set; }

        [JsonProperty("TurnOverOthers")]
        public decimal TURNOVER_OTHERS { get; set; }
    }
    public class FinancialDataProperties
    {      
        [JsonProperty("TotalTurnOverGST")]
        public decimal TOT_TURN_GST { get; set; }

        [JsonProperty("TotalTurnOverOthers")]
        public decimal TOT_TURN_OTHERS { get; set; }

        [JsonProperty("AvgTurnOverGST")]
        public decimal AVG_TURN_GST { get; set; }

        [JsonProperty("AvgTurnOverOthers")]
        public decimal AVG_TURN_OTHERS { get; set; }

        [JsonProperty("Remarks")]
        public string Remarks { get; set; }

        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }

    }
    public class LoanDtlProperties
    {
        [JsonProperty("Productid")]
        public int PRODUCT_ID { get; set; }

        [JsonProperty("Product")]
        public string PRODUCT_NAME { get; set; }

        [JsonProperty("Source")]
        public string SOURCE { get; set; }

        [JsonProperty("Verifiedby")]
        public string VERIFIEDBY { get; set; }

        [JsonProperty("Requested")]
        public decimal REQUESTED_AMOUNT { get; set; }

        [JsonProperty("Proposed")]
        public decimal PROPOSED_AMOUNT { get; set; }

        [JsonProperty("Tenure")]
        public decimal TENURE { get; set; }

        [JsonProperty("ROI")]
        public decimal ROI { get; set; }

        [JsonProperty("EMI")]
        public decimal EMI { get; set; }

    }

    public class AddressProperties
    {
        [JsonProperty("Resaddress")]
        public string resaddress { get; set; }

        [JsonProperty("Offaddress")]
        public string offaddress { get; set; }

    }
    public class CustProfileProperties
    {
        [JsonProperty("customerid")]
        public string customer_id { get; set; }

        [JsonProperty("customername")]
        public string custname { get; set; }

        [JsonConverter(typeof(DateFormatConverter), "dd/MM/yyyy")]
        [JsonProperty("dob")]
        public DateTime dob { get; set; }

        [JsonProperty("resaddr")]
        public string res_addr{ get; set; }

        [JsonProperty("postoffice")]
        public string post_office { get; set; }

        [JsonProperty("resyrs")]
        public string resyrs { get; set; }

        [JsonProperty("ownres")]
        public string ownres { get; set; }

        [JsonProperty("location")]
        public string location { get; set; }

        [JsonProperty("land")]
        public string landmark { get; set; }

        [JsonProperty("Glstatus")]
        public string GL_status { get; set; }

        [JsonProperty("GlCustid")]
        public string GL_cust_id { get; set; }

        [JsonProperty("busnature")]
        public string busnature { get; set; }

        [JsonProperty("noofyrs")]
        public decimal noofyrs_bus { get; set; }

        [JsonProperty("totexp")]
        public decimal totexp { get; set; }

        [JsonProperty("qual")]
        public string qualification { get; set; }

        [JsonProperty("marital")]
        public string marital { get; set; }

        [JsonProperty("noofearnmemb")]
        public int noofearnmemb { get; set; }

        [JsonProperty("noofdep")]
        public int noofdep { get; set; }

        [JsonProperty("mobilephone")]
        public string mobile_phone { get; set; }
        public string type { get; set; }
    }
    public class BankAccDataProperties
    {
        [JsonProperty("customerId")]
        public string Customer_Id { get; set; }
        [JsonProperty("customerName")]
        public string Customer_Name { get; set; }
        [JsonProperty("bankId")]
        public int Bank_Id { get; set; }
        [JsonProperty("bankName")]
        public string Bank_Name { get; set; }
        [JsonProperty("ifsc")]
        public string Ifsc { get; set; }
        [JsonProperty("accountType")]
        public int Account_Type { get; set; }
        [JsonProperty("bankAccountType")]
        public string Bank_Account_Type { get; set; }
        [JsonProperty("accountNumber")]
        public string Account_Number { get; set; }
        [JsonProperty("openingYear")]
        public int Opening_Year { get; set; }
        [JsonProperty("accountNature")]
        public int Account_Nature { get; set; }
        [JsonProperty("bankAccountNature")]
        public string Bank_Account_Nature { get; set; }
        [JsonProperty("verifyFlag")]
        public string Verify_Flag { get; set; }
        [JsonProperty("customeNameInBank")]
        public string Cust_Name_Bank { get; set; }
        [JsonProperty("soaUpload")]
        public string SOA_Upload { get; set; }
        [JsonProperty("uploadRefId")]
        public string Upload_Ref_Id { get; set; }
        [JsonProperty("soaDownload")]
        public string SOA_Download { get; set; }
        [JsonProperty("soaDocId")]
        public string SOA_DocId { get; set; }
        [JsonProperty("soaRdocId")]
        public string SOA_RdocId { get; set; }
        [JsonProperty("SequenceId")]
        public string Seq_Id { get; set; }
        [JsonProperty("applicationId")]
        public int Application_Id { get; set; }
        [JsonProperty("evaluationPeriod")]
        public int Evaluation_Period { get; set; }
        [JsonProperty("creditTranNo")]
        public int Credit_Tran_No { get; set; }
        [JsonProperty("debitTranNo")]
        public int Debit_Tran_No { get; set; }
        [JsonProperty("minimumBalance")]
        public decimal Minimum_Balance { get; set; }
        [JsonProperty("maximumBalance")]
        public decimal Maximum_Balance { get; set; }
        [JsonProperty("averageBalance")]
        public decimal Average_Balance { get; set; }
        [JsonProperty("bounceCheques")]
        public int Bounce_Cheques { get; set; }
        [JsonProperty("withdrawalAmount")]
        public decimal Withdrawal_Amount { get; set; }
        [JsonProperty("outwardChequeReturns")]
        public int Outward_Cheque_Returns { get; set; }
        [JsonProperty("remarks")]
        public string Remarks { get; set; }

        [JsonProperty("credit_tran_no")]
        public string credit_tran_no { get; set; }

        [JsonProperty("debit_tran_no")]
        public string debit_tran_no { get; set; }

        [JsonConverter(typeof(DateFormatConverter), "dd/MM/yyyy")]
        [JsonProperty("fromdate")]
        public DateTime fromdate { get; set; }

        [JsonConverter(typeof(DateFormatConverter), "dd/MM/yyyy")]
        [JsonProperty("todate")]
        public DateTime todate { get; set; }
        [JsonProperty("avg_bank_credit")]
        public decimal avg_bank_credit { get; set; }
        [JsonProperty("total_credit")]
        public decimal total_credit { get; set; }
        [JsonProperty("bank_cust_id")]
        public string bank_cust_id { get; set; }
        [JsonProperty("bank_cust_name")]
        public string bank_cust_name { get; set; }
        [JsonProperty("applicanttype")]
        public string applicant_type { get; set; }
       
    }

    public class CashFlowProperties
    {
        [JsonProperty("ApplicationID")]
        public int APPLICATION_ID { get; set; }

        [JsonProperty("CustomerId")]
        public string CUST_ID { get; set; }

        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [JsonProperty("TotalIncome")]
        public double TOTINC { get; set; }
        [JsonProperty("TotalExpense")]
        public double TOTEXP { get; set; }
        [JsonProperty("BalanceSurplus")]
        public double BALANCE { get; set; }
        [JsonProperty("LessAmount")]
        public double LESSAMOUNT { get; set; }
        [JsonProperty("DscrRatio")]
        public string DSCR { get; set; }
        [JsonProperty("UserId")]
        public int USER_ID { get; set; }
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }
        [JsonProperty("TransactionDate")]
        public DateTime TRA_DT { get; set; }
    }
}
