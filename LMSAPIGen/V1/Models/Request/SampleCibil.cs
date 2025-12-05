using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
        public class SampleCibil
        { 
            public object response { get; set; }
            public Body body { get; set; }
            public Cibilapplicationnoresponse cibilApplicationNoResponse { get; set; }
        }

        public class Body
        {
            public Downloaddocumentresponse downloadDocumentResponse { get; set; }
        }

        public class Downloaddocumentresponse
        {
            public object xmlns { get; set; }
            public Downloaddocumentresult downloadDocumentResult { get; set; }
        }

        public class Downloaddocumentresult
        {
            public string xmlnsa { get; set; }
            public string xmlnsi { get; set; }
            public string[] fileContents { get; set; }
            public string fileContent { get; set; }
            public Aresponse aResponse { get; set; }
        }

        public class Aresponse
        {
            public Dcresponse dcResponse { get; set; }
        }

        public class Dcresponse
        {
            public object status { get; set; }
            public Authentication authentication { get; set; }
            public object responseInfo { get; set; }
        }

        public class Authentication
        {
            public object status { get; set; }
            public object token { get; set; }
        }

        public class Cibilapplicationnoresponse
        {
            public string status { get; set; }
            public string apiStatus { get; set; }
            public string responseMsg { get; set; }
            public Data data { get; set; }
            public object errorList { get; set; }
        }

        public class Data
        {
            public Envelope envelope { get; set; }
        }

        public class Envelope
        {
            public string xmlnss { get; set; }
            public Body1 body { get; set; }
        }

        public class Body1
        {
            public Executexmlstringresponse executeXMLStringResponse { get; set; }
        }

        public class Executexmlstringresponse
        {
            public string xmlns { get; set; }
            public Executexmlstringresult executeXMLStringResult { get; set; }
        }

        public class Executexmlstringresult
        {
            public Dcresponse1 dcResponse { get; set; }
        }

        public class Dcresponse1
        {
            public string status { get; set; }
            public Authentication1 authentication { get; set; }
            public Responseinfo responseInfo { get; set; }
            public Contextdata contextData { get; set; }
        }

        public class Authentication1
        {
            public string Status { get; set; }
            public string Token { get; set; }
        }

        public class Responseinfo
        {
            public string applicationId { get; set; }
            public string solutionSetInstanceId { get; set; }
            public string currentQueue { get; set; }
        }

        public class Contextdata
        {
            public Field[] field { get; set; }
        }

        public class Field
        {
            public string key { get; set; }
            public Applicants applicants { get; set; }
            public Applicationdata applicationData { get; set; }
            public string text { get; set; }
        }

        public class Applicants
        {
            public Applicant applicant { get; set; }
        }

        public class Applicant
        {
            public string nomineeRelation { get; set; }
            public string nomineeName { get; set; }
            public string memberRelationType4 { get; set; }
            public string memberRelationName4 { get; set; }
            public string memberRelationType3 { get; set; }
            public string memberRelationName3 { get; set; }
            public string memberRelationType2 { get; set; }
            public string memberRelationName2 { get; set; }
            public string memberRelationType1 { get; set; }
            public string memberRelationName1 { get; set; }
            public string keyPersonRelation { get; set; }
            public string keyPersonName { get; set; }
            public string memberOtherId3 { get; set; }
            public string memberOtherId3Type { get; set; }
            public string memberOtherId2 { get; set; }
            public string memberOtherId2Type { get; set; }
            public string memberOtherId1 { get; set; }
            public string memberOtherId1Type { get; set; }
            public Addresses addresses { get; set; }
            public Telephones telephones { get; set; }
            public Identifiers identifiers { get; set; }
            public string gender { get; set; }
            public string dateOfBirth { get; set; }
            public string applicantLastName { get; set; }
            public string applicantMiddleName { get; set; }
            public string applicantFirstName { get; set; }
            public string applicantType { get; set; }
            public string nodeIdentifier { get; set; }
            public Dscibilbureau dsCibilBureau { get; set; }
            public string dsAadharEkycOtp { get; set; }
            public object dsTuNtc { get; set; }
        }

        public class Addresses
        {
            public Address address { get; set; }
        }

        public class Address
        {
            public string StateCode { get; set; }
            public string ResidenceType { get; set; }
            public string PinCode { get; set; }
            public string City { get; set; }
            public string AddressType { get; set; }
            public string AddressLine5 { get; set; }
            public string AddressLine4 { get; set; }
            public string AddressLine3 { get; set; }
            public string AddressLine2 { get; set; }
            public string AddressLine1 { get; set; }
        }

        public class Telephones
        {
            public Telephone telephone { get; set; }
        }

        public class Telephone
        {
            public string TelephoneType { get; set; }
            public string TelephoneNumber { get; set; }
            public string TelephoneExtension { get; set; }
        }

        public class Identifiers
        {
            public Identifier identifier { get; set; }
        }

        public class Identifier
        {
            public string IdType { get; set; }
            public string IdNumber { get; set; }
        }

        public class Dscibilbureau
        {
            public Dscibilbureaudata dsCibilBureauData { get; set; }
            public Dscibilbureaustatus dsCibilBureauStatus { get; set; }
            public Response response { get; set; }
        }

        public class Dscibilbureaudata
        {
            public Request request { get; set; }
        }

        public class Request
        {
            public object consumerDetails { get; set; }
        }

        public class Dscibilbureaustatus
        {
            public string trail { get; set; }
        }

        public class Response
        {
            public Cibilbureauresponse cibilBureauResponse { get; set; }
        }

        public class Cibilbureauresponse
        {
            public string bureauResponseRaw { get; set; }
            public Bureauresponsexml bureauResponseXml { get; set; }
            public Secondaryreportxml secondaryReportXml { get; set; }
            public string isSucess { get; set; }
        }

        public class Bureauresponsexml
        {
            public Creditreport creditReport { get; set; }
        }

        public class Creditreport
        {
            public Header header { get; set; }
            public Namesegment nameSegment { get; set; }
            public Idsegment[] idSegment { get; set; }
            public Telephonesegment[] telephoneSegment { get; set; }
            public Scoresegment scoreSegment { get; set; }
            public Address1[] address { get; set; }
            public Enquiry[] enquiry { get; set; }
            public End end { get; set; }
            public Account[] account { get; set; }
        }

        public class Header
        {
            public string segmentTag { get; set; }
            public string version { get; set; }
            public string referenceNumber { get; set; }
            public object futureUse1 { get; set; }
            public string memberCode { get; set; }
            public object password { get; set; }
            public object purpose { get; set; }
            public object amount { get; set; }
            public object futureUse2 { get; set; }
            public object scoreType { get; set; }
            public object outputFormat { get; set; }
            public object responseSize { get; set; }
            public object mediaType { get; set; }
            public object authenticationMethod { get; set; }
        }

        public class Namesegment
        {
            public string length { get; set; }
            public string segmentTag { get; set; }
            public string consumerName1FieldLength { get; set; }
            public string consumerName1 { get; set; }
            public string consumerName2FieldLength { get; set; }
            public string consumerName2 { get; set; }
            public string consumerName3FieldLength { get; set; }
            public string consumerName3 { get; set; }
            public string dateOfBirthFieldLength { get; set; }
            public string dateOfBirth { get; set; }
            public string genderFieldLength { get; set; }
            public string gender { get; set; }
        }

        public class Scoresegment
        {
            public string Length { get; set; }
            public string ScoreName { get; set; }
            public string ScoreCardName { get; set; }
            public string ScoreCardVersion { get; set; }
            public string ScoreDate { get; set; }
            public string Score { get; set; }
        }

        public class End
        {
            public string segmentTag { get; set; }
            public string totalLength { get; set; }
        }

        public class Idsegment
        {
            public string Length { get; set; }
            public string SegmentTag { get; set; }
            public string IDType { get; set; }
            public string IDNumberFieldLength { get; set; }
            public string IDNumber { get; set; }
        }

        public class Telephonesegment
        {
            public string Length { get; set; }
            public string SegmentTag { get; set; }
            public string TelephoneNumberFieldLength { get; set; }
            public string TelephoneNumber { get; set; }
            public string TelephoneType { get; set; }
            public string EnrichedThroughEnquiry { get; set; }
        }

        public class Address1
        {
            public string AddressSegmentTag { get; set; }
            public string Length { get; set; }
            public string SegmentTag { get; set; }
            public string AddressLine1FieldLength { get; set; }
            public string AddressLine1 { get; set; }
            public string StateCode { get; set; }
            public string PinCodeFieldLength { get; set; }
            public string PinCode { get; set; }
            public string AddressCategory { get; set; }
            public string DateReported { get; set; }
            public string EnrichedThroughEnquiry { get; set; }
            public string AddressLine2FieldLength { get; set; }
            public string AddressLine2 { get; set; }
            public string ResidenceCode { get; set; }
            public string AddressLine5FieldLength { get; set; }
            public string AddressLine5 { get; set; }
        }

        public class Enquiry
        {
            public string Length { get; set; }
            public string SegmentTag { get; set; }
            public string DateOfEnquiryFields { get; set; }
            public string EnquiringMemberShortNameFieldLength { get; set; }
            public string EnquiringMemberShortName { get; set; }
            public string EnquiryPurpose { get; set; }
            public string EnquiryAmountFieldLength { get; set; }
            public string EnquiryAmount { get; set; }
        }

        public class Account
        {
            public string Length { get; set; }
            public string SegmentTag { get; set; }
            public Account_Summary_Segment_Fields Account_Summary_Segment_Fields { get; set; }
            public Account_Nonsummary_Segment_Fields Account_NonSummary_Segment_Fields { get; set; }
        }

        public class Account_Summary_Segment_Fields
        {
            public string ReportingMemberShortNameFieldLength { get; set; }
        }

        public class Account_Nonsummary_Segment_Fields
        {
            public string ReportingMemberShortNameFieldLength { get; set; }
            public string ReportingMemberShortName { get; set; }
            public string AccountType { get; set; }
            public string OwenershipIndicator { get; set; }
            public string DateOpenedOrDisbursed { get; set; }
            public string DateOfLastPayment { get; set; }
            public string DateClosed { get; set; }
            public string DateReportedAndCertified { get; set; }
            public string HighCreditOrSanctionedAmountFieldLength { get; set; }
            public string HighCreditOrSanctionedAmount { get; set; }
            public string CurrentBalanceFieldLength { get; set; }
            public string CurrentBalance { get; set; }
            public string PaymentHistory1FieldLength { get; set; }
            public string PaymentHistory1 { get; set; }
            public string PaymentHistory2FieldLength { get; set; }
            public string PaymentHistory2 { get; set; }
            public string PaymentHistoryStartDate { get; set; }
            public string PaymentHistoryEndDate { get; set; }
            public string RateOfInterestFieldLength { get; set; }
            public string RateOfInterest { get; set; }
            public string RepaymentTenureFieldLength { get; set; }
            public string RepaymentTenure { get; set; }
            public string EmiAmountFieldLength { get; set; }
            public string EmiAmount { get; set; }
            public string PaymentFrequency { get; set; }
            public string ActualPaymentAmountFieldLength { get; set; }
            public string ActualPaymentAmount { get; set; }
            public string CreditLimitFieldLength { get; set; }
            public string CreditLimit { get; set; }
            public string CashLimitFieldLength { get; set; }
            public string CashLimit { get; set; }
            public string AmountOverdueFieldLength { get; set; }
            public string AmountOverdue { get; set; }
            public string CIBILRemarksCode { get; set; }
            public string ErrorDisputeRemarksCode1 { get; set; }
            public string ErrorDisputeRemarksCode2 { get; set; }
            public string WrittenOffAndSettled { get; set; }
        }

        public class Secondaryreportxml
        {
            public string root { get; set; }
        }

        public class Applicationdata
        {
            public string formattedReport { get; set; }
            public string mfiBranchReferenceNo { get; set; }
            public string mfiCenterReferenceNo { get; set; }
            public string mfiLoanPurpose { get; set; }
            public string mfiEnquiryAmount { get; set; }
            public string consumerConsentForUIDAIAuthentication { get; set; }
            public string ntcProductType { get; set; }
            public string mfiBureauFlag { get; set; }
            public string idVerificationFlag { get; set; }
            public string dsTuNtcFlag { get; set; }
            public string cibilBureauFlag { get; set; }
            public string password { get; set; }
            public string memberCode { get; set; }
            public string gstStateCode { get; set; }
            public string scoreType { get; set; }
            public string amount { get; set; }
            public string purpose { get; set; }
            public string mfiDocRequest { get; set; }
            public string returnMessage { get; set; }
            public Dttrail dtTrail { get; set; }
            public Milestone milestone { get; set; }
            public string start { get; set; }
            public string inputValReasonCodes { get; set; }
            public string user { get; set; }
            public string businessUnitId { get; set; }
            public string applicationId { get; set; }
            public string solutionSetId { get; set; }
            public string environmentTypeId { get; set; }
            public string environmentType { get; set; }
        }

        public class Dttrail
        {
            public Step step { get; set; }
        }

        public class Step
        {
            public string name { get; set; }
            public string duration { get; set; }
        }

        public class Milestone
        {
            public string step { get; set; }
        }

    
}
