using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class CreditBuraueProperties
    {
        [JsonProperty("ConsumerName")]
        public string CONSUMER_NAME { get; set; }
        [JsonProperty("Dob")]
        public DateTime DOB { get; set; }
        [JsonProperty("Gender")]
        public string GENDER { get; set; }
        [JsonProperty("IncomeTaxID")]
        public string INCOME_TAX_ID { get; set; }
        [JsonProperty("PassportNo")]
        public string PASSPORT_NO { get; set; }
        [JsonProperty("PassportIssueDt")]
        public DateTime PASSPORT_ISSUE_DATE { get; set; }
        [JsonProperty("PassportExpiryDt")]
        public DateTime PASSPORT_EXPIRY_DATE { get; set; }
        [JsonProperty("VotersID")]
        public string VOTERS_ID { get; set; }
        [JsonProperty("DrivingLicenceNo")]
        public string DRIVING_LICENCE_NO { get; set; }
        [JsonProperty("DrivingLicenceIssueDt")]
        public DateTime DRIVING_LICENCE_ISSUE_DATE { get; set; }
        [JsonProperty("DrivingLicenceExpiryDt")]
        public DateTime DRIVING_LICENCE_EXPIRY_DATE { get; set; }
        [JsonProperty("RationCardNo")]
        public string RATION_CARD_NO { get; set; }
        [JsonProperty("UniversalIDNo")]
        public string UNIVERSAL_ID_NO { get; set; }
        [JsonProperty("AdditionalID1")]
        public string ADDITIONAL_ID1 { get; set; }
        [JsonProperty("AdditionalID2")]
        public string ADDITIONAL_ID2 { get; set; }
        [JsonProperty("Mobile")]
        public string MOBILE { get; set; }
        [JsonProperty("ResidenceNo")]
        public string RESIDENCE_NO { get; set; }
        [JsonProperty("OfficeNo")]
        public string OFFICE_NO { get; set; }
        [JsonProperty("ExtensionOffice")]
        public string EXTENSION_OFFICE { get; set; }
        [JsonProperty("TelephoneOther")]
        public string TELEPHONE_OTHER { get; set; }
        [JsonProperty("ExtensionOther")]
        public string EXTENSION_OTHER { get; set; }
        [JsonProperty("EmailID1")]
        public string EMAIL_ID1 { get; set; }
        [JsonProperty("EmailID2")]
        public string EMAIL_ID2 { get; set; }
        [JsonProperty("Address1")]
        public string ADDRESS1 { get; set; }
        [JsonProperty("StateCode1")]
        public string STATE_CODE1 { get; set; }
        [JsonProperty("Pincode1")]
        public string PINCODE1 { get; set; }
        [JsonProperty("AddressCategory1")]
        public string ADDRESS_CATEGORY1 { get; set; }
        [JsonProperty("ResidenceCode1")]
        public string RESIDENCE_CODE1 { get; set; }
        [JsonProperty("Address2")]
        public string ADDRESS2 { get; set; }
        [JsonProperty("StateCode2")]
        public string STATE_CODE2 { get; set; }
        [JsonProperty("Pincode2")]
        public string PINCODE2 { get; set; }
        [JsonProperty("AddressCategory2")]
        public string ADDRESS_CATEGORY2 { get; set; }
        [JsonProperty("ResidenceCode2")]
        public string RESIDENCE_CODE2 { get; set; }
        [JsonProperty("NewMemberCode")]
        public string NEW_MEMBER_CODE { get; set; }
        [JsonProperty("NewMemberShortName")]
        public string NEW_MEMBER_SHORT_NAME { get; set; }
        [JsonProperty("NewAccountNo")]
        public string NEW_ACCOUNT_NO { get; set; }
        [JsonProperty("AccountType")]
        public string ACCOUNT_TYPE { get; set; }
        [JsonProperty("OwnershipIndicator")]
        public string OWNERSHIP_INDICATOR { get; set; }
        [JsonProperty("OpenedDate")]
        public DateTime OPENED_DATE { get; set; }
        [JsonProperty("LastPaymentDt")]
        public DateTime LAST_PAYMENT_DATE { get; set; }
        [JsonProperty("ClosedDate")]
        public DateTime CLOSED_DATE { get; set; }
        [JsonProperty("ReportedDate")]
        public DateTime REPORTED_DATE { get; set; }
        [JsonProperty("SanctionedAmt")]
        public decimal SANCTIONED_AMOUNT { get; set; }
        [JsonProperty("CurrentBalance")]
        public decimal CURRENT_BALANCE { get; set; }
        [JsonProperty("OverdueAmt")]
        public decimal OVERDUE_AMT { get; set; }
        [JsonProperty("NoofDaysPastDue")]
        public int NO_OF_DAYS_PAST_DUE { get; set; }
        [JsonProperty("OldMBRCode")]
        public string OLD_MBR_CODE { get; set; }
        [JsonProperty("OldMBRShortName")]
        public string OLD_MBR_SHORT_NAME { get; set; }
        [JsonProperty("OldAccountNo")]
        public string OLD_ACCOUNT_NO { get; set; }
        [JsonProperty("OldAccountType")]
        public string OLD_ACCOUNT_TYPE { get; set; }
        [JsonProperty("OldOwnershipIndicator")]
        public string OLD_OWNERSHIP_INDICATOR { get; set; }
        [JsonProperty("SuitFiled")]
        public string SUIT_FILED { get; set; }
        [JsonProperty("SettledStatus")]
        public string SETTLED_STATUS { get; set; }
        [JsonProperty("AssetClassification")]
        public string ASSET_CLASSIFICATION { get; set; }
        [JsonProperty("CollateralValue")]
        public decimal COLLATERAL_VALUE { get; set; }
        [JsonProperty("CollateralType")]
        public string COLLATERAL_TYPE { get; set; }
        [JsonProperty("CreditLimit")]
        public decimal CREDIT_LIMIT { get; set; }
        [JsonProperty("CashLimit")]
        public decimal CASH_LIMIT { get; set; }
        [JsonProperty("InterestRate")]
        public decimal INTEREST_RATE { get; set; }
        [JsonProperty("RepaymentTenure")]
        public int REPAYMENT_TENURE { get; set; }
        [JsonProperty("EmiAmount")]
        public decimal EMI_AMOUNT { get; set; }
        [JsonProperty("WrittenoffAmt")]
        public decimal WRITTEN_OFF_AMOUNT { get; set; }
        [JsonProperty("WrittenoffPrincipalAmt")]
        public decimal WRITTEN_OFF_PRINCIPAL_AMOUNT { get; set; }
        [JsonProperty("SettlementAmt")]
        public decimal SETTLEMENT_AMOUNT { get; set; }
        [JsonProperty("PaymentFreequency")]
        public string PAYMENT_FREEQUENCY { get; set; }
        [JsonProperty("ActualPaymentAmt")]
        public decimal ACTUAL_PAYMENT_AMOUNT { get; set; }
        [JsonProperty("OccupationCode")]
        public string OCCUPATION_CODE { get; set; }
        [JsonProperty("Income")]
        public decimal INCOME { get; set; }
        [JsonProperty("GrossIncomeIndicator")]
        public string GROSS_INCOME_INDICATOR { get; set; }
        [JsonProperty("AnnualIncomeIndicator")]
        public string ANNUAL_INCOME_INDICATOR { get; set; }
          
    }
}
