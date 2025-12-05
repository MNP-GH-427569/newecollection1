using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Response
{
        public class EuifaxResponse
        {
            public Inquiryresponse inquiryResponse { get; set; }
        }

        public class Inquiryresponse
        {
            public Inquiryresponseheader inquiryResponseHeader { get; set; }
            public Inquiryrequestinfo inquiryRequestInfo { get; set; }
            public Score4[] scores { get; set; }
            public Externalrequestparam[] externalRequestParams { get; set; }
            public Reportdata reportData { get; set; }
            public Externalrespons[] externalResponses { get; set; }
        }

        public class Inquiryresponseheader
        {
            public string customerCode { get; set; }
            public string customerName { get; set; }
            public string clientID { get; set; }
            public string custRefField { get; set; }
            public string reportOrderNO { get; set; }
            public string productCode { get; set; }
            public string productVersion { get; set; }
            public string successCode { get; set; }
            public string matchType { get; set; }
            public string date { get; set; }
            public string time { get; set; }
            public string hitCode { get; set; }
            public string[] productCodes { get; set; }
        }

        public class Inquiryrequestinfo
        {
            public int inquiryPurpose { get; set; }
            public int transactionAmount { get; set; }
            public bool transactionAmountSpecified { get; set; }
            public string additionalSearchField { get; set; }
            public string fullName { get; set; }
            public string firstName { get; set; }
            public string middleName { get; set; }
            public string lastName { get; set; }
            public Familydetails familyDetails { get; set; }
            public string additionalId1 { get; set; }
            public string additionalId2 { get; set; }
            public string addrLine1 { get; set; }
            public string street { get; set; }
            public string locality1 { get; set; }
            public string locality2 { get; set; }
            public string city { get; set; }
            public int state { get; set; }
            public bool stateSpecified { get; set; }
            public string postal { get; set; }
            public Inquiryaddress[] inquiryAddresses { get; set; }
            public Inquiryphone[] inquiryPhones { get; set; }
            public DateTime dob { get; set; }
            public int maritalStatus { get; set; }
            public bool maritalStatusSpecified { get; set; }
            public int gender { get; set; }
            public bool genderSpecified { get; set; }
            public string nationalIdCard { get; set; }
            public string rationCard { get; set; }
            public string panId { get; set; }
            public string passportId { get; set; }
            public string voterId { get; set; }
            public Homephone homePhone { get; set; }
            public string mobilePhone { get; set; }
            public string driverLicense { get; set; }
            public Requestaccountdetails requestAccountDetails { get; set; }
            public Inquirycommonaccountdetail[] inquiryCommonAccountDetails { get; set; }
            public string inquiryFieldsDsv { get; set; }
            public Inquiryemail[] inquiryEmails { get; set; }
            public Customfield[] customFields { get; set; }
        }

        public class Familydetails
        {
            public Additionalnameinfo[] additionalNameInfo { get; set; }
            public int noOfDependents { get; set; }
            public bool noOfDependentsSpecified { get; set; }
        }

        public class Additionalnameinfo
        {
            public string additionalName { get; set; }
            public int additionalNameType { get; set; }
            public bool additionalNameTypeSpecified { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
        }

        public class Homephone
        {
            public string phoneNumber { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Requestaccountdetails
        {
            public string accountNumber { get; set; }
            public string branchIDMFI { get; set; }
            public string kendraIDMFI { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
        }

        public class Inquiryaddress
        {
            public string addressLine { get; set; }
            public string street { get; set; }
            public string locality1 { get; set; }
            public string locality2 { get; set; }
            public string city { get; set; }
            public int state { get; set; }
            public string postal { get; set; }
            public int addressType { get; set; }
            public bool addressTypeSpecified { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
        }

        public class Inquiryphone
        {
            public string countryCode { get; set; }
            public string areaCode { get; set; }
            public string number { get; set; }
            public string phoneNumberExtension { get; set; }
            public int phoneType { get; set; }
            public bool phoneTypeSpecified { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
        }

        public class Inquirycommonaccountdetail
        {
            public string accountNumber { get; set; }
            public string branchIDMFI { get; set; }
            public string kendraIDMFI { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
        }

        public class Inquiryemail
        {
            public string emailType { get; set; }
            public string emailValue { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
        }

        public class Customfield
        {
            public string key { get; set; }
            public string value { get; set; }
            public string seq { get; set; }
        }

        public class Reportdata
        {
            public Error[] error { get; set; }
            public Verifyidresponse verifyIDResponse { get; set; }
            public Idandcontactinfo idAndContactInfo { get; set; }
            public Incomedetail[] incomeDetails { get; set; }
            public Employmentinfo[] employmentInfo { get; set; }
            public Score score { get; set; }
            public Incomerisk incomeRisk { get; set; }
            public Incomeemi incomeEMI { get; set; }
            public Equifaxscore equifaxScore { get; set; }
            public Accountssummary accountsSummary { get; set; }
            public Accounts accounts { get; set; }
            public Accountsummary accountSummary { get; set; }
            public Grpballoansaccountsummary grpBalLoansAccountSummary { get; set; }
            public Recentactivities recentActivities { get; set; }
            public Otherkeyind otherKeyInd { get; set; }
            public Enquirysummary enquirySummary { get; set; }
            public Enquiry1[] enquiries { get; set; }
            public Accountdetail[] accountDetails { get; set; }
            public Grpballoansaccountdetail[] grpBalLoansAccountDetails { get; set; }
            public Groupcreditsummary[] groupCreditSummary { get; set; }
            public Glossary glossary { get; set; }
            public string disclaimer { get; set; }
            public Scoringelement1[] scoringElements { get; set; }
            public Consumerdispute[] consumerDisputes { get; set; }
            public Telecomresponse telecomResponse { get; set; }
            public Prescreenresponse prescreenResponse { get; set; }
            public Dimensionalvariable dimensionalVariable { get; set; }
            public Graduationscore graduationScore { get; set; }
            public Scoredetail[] scoreDetails { get; set; }
            public Decision[] decisions { get; set; }
            public Prattribute[] prAttributes { get; set; }
        }

        public class Verifyidresponse
        {
            public Vidnsdlrespons[] vidNsdlResponses { get; set; }
            public Viduidairespons[] vidUidaiResponses { get; set; }
            public Vidvoterrespons[] vidVoterResponses { get; set; }
        }

        public class Vidnsdlrespons
        {
            public Nsdlrequest nsdlRequest { get; set; }
            public Nsdlresponse nsdlResponse { get; set; }
        }

        public class Nsdlrequest
        {
            public string panNumber { get; set; }
            public string source { get; set; }
        }

        public class Nsdlresponse
        {
            public int nsdlRespId { get; set; }
            public string pan { get; set; }
            public string percentMatch { get; set; }
            public string panStatus { get; set; }
            public string title { get; set; }
            public string firstName { get; set; }
            public string middleName { get; set; }
            public string lastName { get; set; }
            public string lastUpdatedDate { get; set; }
            public string origNSDLResponse { get; set; }
            public string returnCode { get; set; }
            public string returnCodeDesc { get; set; }
            public DateTime runDateTime { get; set; }
            public bool runDateTimeSpecified { get; set; }
            public string errorRespMessage { get; set; }
        }

        public class Viduidairespons
        {
            public Uidairequest uidaiRequest { get; set; }
            public Uidairesponse uidaiResponse { get; set; }
        }

        public class Uidairequest
        {
            public string uidai { get; set; }
            public string name { get; set; }
            public string source { get; set; }
        }

        public class Uidairesponse
        {
            public string uidaiResponse1 { get; set; }
            public string nameResponse { get; set; }
            public string returnCode { get; set; }
            public string returnCodeDesc { get; set; }
            public DateTime runDateTime { get; set; }
            public bool runDateTimeSpecified { get; set; }
            public string errorRespMessage { get; set; }
        }

        public class Vidvoterrespons
        {
            public Voterrequest voterRequest { get; set; }
            public Voterresponse voterResponse { get; set; }
        }

        public class Voterrequest
        {
            public string voterId { get; set; }
            public string source { get; set; }
        }

        public class Voterresponse
        {
            public string voterRespId { get; set; }
            public string voter { get; set; }
            public string percentMatch { get; set; }
            public string title { get; set; }
            public string firstName { get; set; }
            public string middleName { get; set; }
            public string lastName { get; set; }
            public string lastUpdatedDate { get; set; }
            public string guardianName { get; set; }
            public string guardianType { get; set; }
            public string gender { get; set; }
            public string age { get; set; }
            public string address { get; set; }
            public string hno { get; set; }
            public string section { get; set; }
            public string city_village_name { get; set; }
            public string postoffice { get; set; }
            public string panchayat { get; set; }
            public string tehsil { get; set; }
            public string district { get; set; }
            public string pincode { get; set; }
            public string pincode2 { get; set; }
            public string state { get; set; }
            public string voterResponse1 { get; set; }
            public string returnCode { get; set; }
            public string returnCodeDesc { get; set; }
            public DateTime runDateTime { get; set; }
            public bool runDateTimeSpecified { get; set; }
            public string errorRespMessage { get; set; }
        }

        public class Idandcontactinfo
        {
            public Personalinfo personalInfo { get; set; }
            public Identityinfo identityInfo { get; set; }
            public Addressinfo[] addressInfo { get; set; }
            public Familydetails1 familyDetails { get; set; }
            public Phoneinfo[] phoneInfo { get; set; }
            public Emailaddressinfo[] emailAddressInfo { get; set; }
        }

        public class Personalinfo
        {
            public Name1 name { get; set; }
            public Previousname[] previousName { get; set; }
            public Aliasnameinfo aliasNameInfo { get; set; }
            public DateTime dateOfBirth { get; set; }
            public bool dateOfBirthSpecified { get; set; }
            public int gender { get; set; }
            public bool genderSpecified { get; set; }
            public Age age { get; set; }
            public Placeofbirthinfo placeOfBirthInfo { get; set; }
            public string totalIncome { get; set; }
            public string occupation { get; set; }
            public int maritalStatus { get; set; }
            public bool maritalStatusSpecified { get; set; }
        }

        public class Name1
        {
            public string[] items { get; set; }
            public int[] itemsElementName { get; set; }
        }

        public class Aliasnameinfo
        {
            public string aliasName { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Age
        {
            public string age { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Placeofbirthinfo
        {
            public string cityOfBirth { get; set; }
            public string stateOfBirth { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Previousname
        {
            public string[] items { get; set; }
            public int[] itemsElementName { get; set; }
        }

        public class Identityinfo
        {
            public Panid[] panId { get; set; }
            public Passportid[] passportID { get; set; }
            public Driverlicence[] driverLicence { get; set; }
            public Voterid[] voterID { get; set; }
            public Nationalidcard[] nationalIDCard { get; set; }
            public Rationcard[] rationCard { get; set; }
            public Idcard[] idCard { get; set; }
            public Photocreditcard[] photoCreditCard { get; set; }
            public Idother[] idOther { get; set; }
        }

        public class Panid
        {
            public string idNumber { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Passportid
        {
            public string idNumber { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Driverlicence
        {
            public string idNumber { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Voterid
        {
            public string idNumber { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Nationalidcard
        {
            public string idNumber { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Rationcard
        {
            public string idNumber { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Idcard
        {
            public string idNumber { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Photocreditcard
        {
            public string idNumber { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Idother
        {
            public string idNumber { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Familydetails1
        {
            public Additionalnameinfo1[] additionalNameInfo { get; set; }
            public int noOfDependents { get; set; }
            public bool noOfDependentsSpecified { get; set; }
        }

        public class Additionalnameinfo1
        {
            public string additionalName { get; set; }
            public int additionalNameType { get; set; }
            public bool additionalNameTypeSpecified { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
        }

        public class Addressinfo
        {
            public string address { get; set; }
            public string state { get; set; }
            public int postal { get; set; }
            public bool postalSpecified { get; set; }
            public string type { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Phoneinfo
        {
            public string countryCode { get; set; }
            public string areaCode { get; set; }
            public string number { get; set; }
            public string phoneNumberExtension { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
            public int typeCode { get; set; }
            public bool typeCodeSpecified { get; set; }
        }

        public class Emailaddressinfo
        {
            public string emailAddress { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Score
        {
            public string name { get; set; }
            public string description { get; set; }
            public string value { get; set; }
            public string reasonCode { get; set; }
        }

        public class Incomerisk
        {
            public string name { get; set; }
            public string incomeRiskModel { get; set; }
            public string description { get; set; }
            public string value { get; set; }
        }

        public class Incomeemi
        {
            public string name { get; set; }
            public string estimatedEMI { get; set; }
            public string overallSanctionedAmoutOfBorrowerAcct { get; set; }
            public string sanctionAmountCoveredByEstimatedEMI { get; set; }
            public string sanctionAmountNotCoveredByEstimatedEMI { get; set; }
            public string sanctionAmountOfNonBorrowerAcct { get; set; }
            public string description { get; set; }
            public string value { get; set; }
        }

        public class Equifaxscore
        {
            public Retail retail { get; set; }
            public Mfi mfi { get; set; }
        }

        public class Retail
        {
            public Score1 score { get; set; }
        }

        public class Score1
        {
            public string name { get; set; }
            public string description { get; set; }
            public string value { get; set; }
            public string reasonCode { get; set; }
        }

        public class Mfi
        {
            public Score2 score { get; set; }
        }

        public class Score2
        {
            public string name { get; set; }
            public string description { get; set; }
            public string value { get; set; }
            public string reasonCode { get; set; }
        }

        public class Accountssummary
        {
            public Consolidatecreditsummary consolidateCreditSummary { get; set; }
        }

        public class Consolidatecreditsummary
        {
            public Overall overAll { get; set; }
            public Retail1 retail { get; set; }
            public Microfinance microfinance { get; set; }
        }

        public class Overall
        {
            public int numberOfOpenAccounts { get; set; }
            public bool numberOfOpenAccountsSpecified { get; set; }
            public int numberOfPastDueAccounts { get; set; }
            public bool numberOfPastDueAccountsSpecified { get; set; }
            public int totalOutstandingBalance { get; set; }
            public bool totalOutstandingBalanceSpecified { get; set; }
        }

        public class Retail1
        {
            public int numberofOpenAccounts { get; set; }
            public bool numberofOpenAccountsSpecified { get; set; }
            public int numberofPastDueAccounts { get; set; }
            public bool numberofPastDueAccountsSpecified { get; set; }
            public int totalOutstandinglBalance { get; set; }
            public bool totalOutstandinglBalanceSpecified { get; set; }
            public int totalAccounts { get; set; }
            public bool totalAccountsSpecified { get; set; }
            public int totalPastDueAmount { get; set; }
            public bool totalPastDueAmountSpecified { get; set; }
            public string recentAccount { get; set; }
            public int totalSanctionAmount { get; set; }
            public bool totalSanctionAmountSpecified { get; set; }
            public int totalHighCredit { get; set; }
            public bool totalHighCreditSpecified { get; set; }
            public string oldestAccount { get; set; }
        }

        public class Microfinance
        {
            public int numberofOpenAccounts { get; set; }
            public bool numberofOpenAccountsSpecified { get; set; }
            public int numberofPastDueAccounts { get; set; }
            public bool numberofPastDueAccountsSpecified { get; set; }
            public int totalOutstandingBalance { get; set; }
            public bool totalOutstandingBalanceSpecified { get; set; }
            public string recentAccount { get; set; }
            public int installmentAmount { get; set; }
            public bool installmentAmountSpecified { get; set; }
            public int totalPastDueAmount { get; set; }
            public bool totalPastDueAmountSpecified { get; set; }
        }

        public class Accounts
        {
            public Retail2[] retails { get; set; }
            public Microfinance1[] microfinances { get; set; }
        }

        public class Retail2
        {
            public Additionalmfidetails additionalMFIDetails { get; set; }
            public string clientName { get; set; }
            public string accountNumber { get; set; }
            public int currentBalance { get; set; }
            public bool currentBalanceSpecified { get; set; }
            public string institution { get; set; }
            public string accountType1 { get; set; }
            public string ownershipType { get; set; }
            public int balance { get; set; }
            public bool balanceSpecified { get; set; }
            public int pastDueAmount { get; set; }
            public bool pastDueAmountSpecified { get; set; }
            public string datePastDue { get; set; }
            public int disbursedAmount { get; set; }
            public bool disbursedAmountSpecified { get; set; }
            public string loanCategory { get; set; }
            public string loanPurpose { get; set; }
            public int lastPayment { get; set; }
            public bool lastPaymentSpecified { get; set; }
            public int writeOffAmount { get; set; }
            public bool writeOffAmountSpecified { get; set; }
            public string open { get; set; }
            public int sanctionAmount { get; set; }
            public bool sanctionAmountSpecified { get; set; }
            public int highCredit { get; set; }
            public bool highCreditSpecified { get; set; }
            public DateTime lastPaymentDate { get; set; }
            public bool lastPaymentDateSpecified { get; set; }
            public DateTime dateReported { get; set; }
            public bool dateReportedSpecified { get; set; }
            public DateTime dateOpened { get; set; }
            public bool dateOpenedSpecified { get; set; }
            public DateTime dateClosed { get; set; }
            public bool dateClosedSpecified { get; set; }
            public string reason { get; set; }
            public DateTime dateWrittenOff { get; set; }
            public bool dateWrittenOffSpecified { get; set; }
            public string loanCycleID { get; set; }
            public DateTime dateSanctioned { get; set; }
            public bool dateSanctionedSpecified { get; set; }
            public DateTime dateApplied { get; set; }
            public bool dateAppliedSpecified { get; set; }
            public string interestRate { get; set; }
            public int appliedAmount { get; set; }
            public bool appliedAmountSpecified { get; set; }
            public int noOfInstallments { get; set; }
            public bool noOfInstallmentsSpecified { get; set; }
            public string repaymentTenure { get; set; }
            public string disputeCode { get; set; }
            public int installmentAmount { get; set; }
            public bool installmentAmountSpecified { get; set; }
            public Keyperson keyPerson { get; set; }
            public Nominee nominee { get; set; }
            public string termFrequency { get; set; }
            public int creditLimit { get; set; }
            public bool creditLimitSpecified { get; set; }
            public string collateralValue { get; set; }
            public string collateralType { get; set; }
            public string accountStatus { get; set; }
            public string assetClassification { get; set; }
            public string suitFiledStatus { get; set; }
            public History48months[] history48Months { get; set; }
            public History24months[] history24Months { get; set; }
            public string branchIDMFI { get; set; }
            public string kendraIDMFI { get; set; }
            public int daysPastDue { get; set; }
            public bool daysPastDueSpecified { get; set; }
            public string typeOfInsurance { get; set; }
            public int insurancePolicyAmount { get; set; }
            public bool insurancePolicyAmountSpecified { get; set; }
            public int numberOfMeetingsHeld { get; set; }
            public bool numberOfMeetingsHeldSpecified { get; set; }
            public int numberOfMeetingsMissed { get; set; }
            public bool numberOfMeetingsMissedSpecified { get; set; }
            public int maxDaysPastDue { get; set; }
            public bool maxDaysPastDueSpecified { get; set; }
            public string institutionType { get; set; }
            public string typeCode { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public int id { get; set; }
            public bool idSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Additionalmfidetails
        {
            public string mfiClientFullname { get; set; }
            public string mfidob { get; set; }
            public string mfiGender { get; set; }
            public Mfiidentification mfiIdentification { get; set; }
            public Mfiaddress mfiAddress { get; set; }
            public Phone[] phone { get; set; }
            public string memberId { get; set; }
            public int id { get; set; }
            public bool idSpecified { get; set; }
        }

        public class Mfiidentification
        {
            public string mfiVoterID { get; set; }
            public string mfipanCardID { get; set; }
            public string mfiRationCard { get; set; }
            public string mfiuid { get; set; }
            public string mfiOtherID { get; set; }
        }

        public class Mfiaddress
        {
            public Additionaladdressdetail[] additionalAddressDetails { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
        }

        public class Additionaladdressdetail
        {
            public string mfiAddressline { get; set; }
            public string mfiState { get; set; }
            public string mfiPostalPIN { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
        }

        public class Phone
        {
            public string countryCode { get; set; }
            public string areaCode { get; set; }
            public string number { get; set; }
            public string phoneNumberExtension { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
            public int typeCode { get; set; }
            public bool typeCodeSpecified { get; set; }
        }

        public class Keyperson
        {
            public string name { get; set; }
            public string relationType { get; set; }
        }

        public class Nominee
        {
            public string name { get; set; }
            public string relationType { get; set; }
        }

        public class History48months
        {
            public string paymentStatus { get; set; }
            public string suitFiledStatus { get; set; }
            public string assetClassificationStatus { get; set; }
            public string key { get; set; }
        }

        public class History24months
        {
            public string paymentStatus { get; set; }
            public string suitFiledStatus { get; set; }
            public string assetClassificationStatus { get; set; }
            public string key { get; set; }
        }

        public class Microfinance1
        {
            public Additionalmfidetails1 additionalMFIDetails { get; set; }
            public string clientName { get; set; }
            public string accountNumber { get; set; }
            public int currentBalance { get; set; }
            public bool currentBalanceSpecified { get; set; }
            public string institution { get; set; }
            public string accountType1 { get; set; }
            public string ownershipType { get; set; }
            public int balance { get; set; }
            public bool balanceSpecified { get; set; }
            public int pastDueAmount { get; set; }
            public bool pastDueAmountSpecified { get; set; }
            public string datePastDue { get; set; }
            public int disbursedAmount { get; set; }
            public bool disbursedAmountSpecified { get; set; }
            public string loanCategory { get; set; }
            public string loanPurpose { get; set; }
            public int lastPayment { get; set; }
            public bool lastPaymentSpecified { get; set; }
            public int writeOffAmount { get; set; }
            public bool writeOffAmountSpecified { get; set; }
            public string open { get; set; }
            public int sanctionAmount { get; set; }
            public bool sanctionAmountSpecified { get; set; }
            public int highCredit { get; set; }
            public bool highCreditSpecified { get; set; }
            public DateTime lastPaymentDate { get; set; }
            public bool lastPaymentDateSpecified { get; set; }
            public DateTime dateReported { get; set; }
            public bool dateReportedSpecified { get; set; }
            public DateTime dateOpened { get; set; }
            public bool dateOpenedSpecified { get; set; }
            public DateTime dateClosed { get; set; }
            public bool dateClosedSpecified { get; set; }
            public string reason { get; set; }
            public DateTime dateWrittenOff { get; set; }
            public bool dateWrittenOffSpecified { get; set; }
            public string loanCycleID { get; set; }
            public DateTime dateSanctioned { get; set; }
            public bool dateSanctionedSpecified { get; set; }
            public DateTime dateApplied { get; set; }
            public bool dateAppliedSpecified { get; set; }
            public string interestRate { get; set; }
            public int appliedAmount { get; set; }
            public bool appliedAmountSpecified { get; set; }
            public int noOfInstallments { get; set; }
            public bool noOfInstallmentsSpecified { get; set; }
            public string repaymentTenure { get; set; }
            public string disputeCode { get; set; }
            public int installmentAmount { get; set; }
            public bool installmentAmountSpecified { get; set; }
            public Keyperson1 keyPerson { get; set; }
            public Nominee1 nominee { get; set; }
            public string termFrequency { get; set; }
            public int creditLimit { get; set; }
            public bool creditLimitSpecified { get; set; }
            public string collateralValue { get; set; }
            public string collateralType { get; set; }
            public string accountStatus { get; set; }
            public string assetClassification { get; set; }
            public string suitFiledStatus { get; set; }
            public History48months1[] history48Months { get; set; }
            public History24months1[] history24Months { get; set; }
            public string branchIDMFI { get; set; }
            public string kendraIDMFI { get; set; }
            public int daysPastDue { get; set; }
            public bool daysPastDueSpecified { get; set; }
            public string typeOfInsurance { get; set; }
            public int insurancePolicyAmount { get; set; }
            public bool insurancePolicyAmountSpecified { get; set; }
            public int numberOfMeetingsHeld { get; set; }
            public bool numberOfMeetingsHeldSpecified { get; set; }
            public int numberOfMeetingsMissed { get; set; }
            public bool numberOfMeetingsMissedSpecified { get; set; }
            public int maxDaysPastDue { get; set; }
            public bool maxDaysPastDueSpecified { get; set; }
            public string institutionType { get; set; }
            public string typeCode { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public int id { get; set; }
            public bool idSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Additionalmfidetails1
        {
            public string mfiClientFullname { get; set; }
            public string mfidob { get; set; }
            public string mfiGender { get; set; }
            public Mfiidentification1 mfiIdentification { get; set; }
            public Mfiaddress1 mfiAddress { get; set; }
            public Phone1[] phone { get; set; }
            public string memberId { get; set; }
            public int id { get; set; }
            public bool idSpecified { get; set; }
        }

        public class Mfiidentification1
        {
            public string mfiVoterID { get; set; }
            public string mfipanCardID { get; set; }
            public string mfiRationCard { get; set; }
            public string mfiuid { get; set; }
            public string mfiOtherID { get; set; }
        }

        public class Mfiaddress1
        {
            public Additionaladdressdetail1[] additionalAddressDetails { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
        }

        public class Additionaladdressdetail1
        {
            public string mfiAddressline { get; set; }
            public string mfiState { get; set; }
            public string mfiPostalPIN { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
        }

        public class Phone1
        {
            public string countryCode { get; set; }
            public string areaCode { get; set; }
            public string number { get; set; }
            public string phoneNumberExtension { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
            public int typeCode { get; set; }
            public bool typeCodeSpecified { get; set; }
        }

        public class Keyperson1
        {
            public string name { get; set; }
            public string relationType { get; set; }
        }

        public class Nominee1
        {
            public string name { get; set; }
            public string relationType { get; set; }
        }

        public class History48months1
        {
            public string paymentStatus { get; set; }
            public string suitFiledStatus { get; set; }
            public string assetClassificationStatus { get; set; }
            public string key { get; set; }
        }

        public class History24months1
        {
            public string paymentStatus { get; set; }
            public string suitFiledStatus { get; set; }
            public string assetClassificationStatus { get; set; }
            public string key { get; set; }
        }

        public class Accountsummary
        {
            public int noOfAccounts { get; set; }
            public bool noOfAccountsSpecified { get; set; }
            public int noOfActiveAccounts { get; set; }
            public bool noOfActiveAccountsSpecified { get; set; }
            public int noOfWriteOffs { get; set; }
            public bool noOfWriteOffsSpecified { get; set; }
            public int totalPastDue { get; set; }
            public bool totalPastDueSpecified { get; set; }
            public string mostSevereStatusWithIn24Months { get; set; }
            public int singleHighestCredit { get; set; }
            public bool singleHighestCreditSpecified { get; set; }
            public int singleHighestSanctionAmount { get; set; }
            public bool singleHighestSanctionAmountSpecified { get; set; }
            public int totalHighCredit { get; set; }
            public bool totalHighCreditSpecified { get; set; }
            public int averageOpenBalance { get; set; }
            public bool averageOpenBalanceSpecified { get; set; }
            public int singleHighestBalance { get; set; }
            public bool singleHighestBalanceSpecified { get; set; }
            public int noOfPastDueAccounts { get; set; }
            public bool noOfPastDueAccountsSpecified { get; set; }
            public int noOfZeroBalanceAccounts { get; set; }
            public bool noOfZeroBalanceAccountsSpecified { get; set; }
            public string recentAccount { get; set; }
            public string oldestAccount { get; set; }
            public int totalBalanceAmount { get; set; }
            public bool totalBalanceAmountSpecified { get; set; }
            public int totalSanctionAmount { get; set; }
            public bool totalSanctionAmountSpecified { get; set; }
            public int totalCreditLimit { get; set; }
            public bool totalCreditLimitSpecified { get; set; }
            public int totalMonthlyPaymentAmount { get; set; }
            public bool totalMonthlyPaymentAmountSpecified { get; set; }
            public int totalWrittenOffAmount { get; set; }
            public bool totalWrittenOffAmountSpecified { get; set; }
        }

        public class Grpballoansaccountsummary
        {
            public int noOfAccounts { get; set; }
            public bool noOfAccountsSpecified { get; set; }
            public int noOfActiveAccounts { get; set; }
            public bool noOfActiveAccountsSpecified { get; set; }
            public int noOfWriteOffs { get; set; }
            public bool noOfWriteOffsSpecified { get; set; }
            public int totalPastDue { get; set; }
            public bool totalPastDueSpecified { get; set; }
            public string mostSevereStatusWithIn24Months { get; set; }
            public int singleHighestCredit { get; set; }
            public bool singleHighestCreditSpecified { get; set; }
            public int singleHighestSanctionAmount { get; set; }
            public bool singleHighestSanctionAmountSpecified { get; set; }
            public int totalHighCredit { get; set; }
            public bool totalHighCreditSpecified { get; set; }
            public int averageOpenBalance { get; set; }
            public bool averageOpenBalanceSpecified { get; set; }
            public int singleHighestBalance { get; set; }
            public bool singleHighestBalanceSpecified { get; set; }
            public int noOfPastDueAccounts { get; set; }
            public bool noOfPastDueAccountsSpecified { get; set; }
            public int noOfZeroBalanceAccounts { get; set; }
            public bool noOfZeroBalanceAccountsSpecified { get; set; }
            public string recentAccount { get; set; }
            public string oldestAccount { get; set; }
            public int totalBalanceAmount { get; set; }
            public bool totalBalanceAmountSpecified { get; set; }
            public int totalSanctionAmount { get; set; }
            public bool totalSanctionAmountSpecified { get; set; }
            public int totalCreditLimit { get; set; }
            public bool totalCreditLimitSpecified { get; set; }
            public int totalMonthlyPaymentAmount { get; set; }
            public bool totalMonthlyPaymentAmountSpecified { get; set; }
            public int totalWrittenOffAmount { get; set; }
            public bool totalWrittenOffAmountSpecified { get; set; }
        }

        public class Recentactivities
        {
            public int accountsDeliquent { get; set; }
            public bool accountsDeliquentSpecified { get; set; }
            public int accountsOpened { get; set; }
            public bool accountsOpenedSpecified { get; set; }
            public int totalInquiries { get; set; }
            public bool totalInquiriesSpecified { get; set; }
            public int accountsUpdated { get; set; }
            public bool accountsUpdatedSpecified { get; set; }
        }

        public class Otherkeyind
        {
            public string ageOfOldestTrade { get; set; }
            public string numberOfOpenTrades { get; set; }
            public string allLinesEVERWritten { get; set; }
            public string allLinesEVERWrittenIn9Months { get; set; }
            public string allLinesEVERWrittenIn6Months { get; set; }
        }

        public class Enquirysummary
        {
            public string purpose { get; set; }
            public string total { get; set; }
            public string past30Days { get; set; }
            public string past12Months { get; set; }
            public string past24Months { get; set; }
            public string recent { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Glossary
        {
            public Accountstatu[] accountStatus { get; set; }
            public Paymenthistorystatu[] paymentHistoryStatus { get; set; }
            public Assetclassificationstatu[] assetClassificationStatus { get; set; }
            public Suitfiledstatu[] suitFiledStatus { get; set; }
        }

        public class Accountstatu
        {
            public string statusCode { get; set; }
            public string description { get; set; }
        }

        public class Paymenthistorystatu
        {
            public string statusCode { get; set; }
            public string description { get; set; }
        }

        public class Assetclassificationstatu
        {
            public string statusCode { get; set; }
            public string description { get; set; }
        }

        public class Suitfiledstatu
        {
            public string statusCode { get; set; }
            public string description { get; set; }
        }

        public class Telecomresponse
        {
            public string trField1 { get; set; }
            public string trField2 { get; set; }
            public string trField3 { get; set; }
            public string trField4 { get; set; }
            public string trField5 { get; set; }
            public string trField6 { get; set; }
            public string trField7 { get; set; }
            public string trField8 { get; set; }
            public string trField9 { get; set; }
            public string trField10 { get; set; }
            public string trField11 { get; set; }
        }

        public class Prescreenresponse
        {
            public Headerdata headerData { get; set; }
            public Piidata piiData { get; set; }
            public Bureauattributes bureauAttributes { get; set; }
            public Nonbureauattributes nonBureauAttributes { get; set; }
            public Responsedata responseData { get; set; }
        }

        public class Headerdata
        {
            public string memberNumber { get; set; }
            public string productCode { get; set; }
        }

        public class Piidata
        {
            public string firstName { get; set; }
            public string middleName { get; set; }
            public string lastName { get; set; }
            public Addresss[] addresses { get; set; }
            public Phone2[] phones { get; set; }
            public string panCard { get; set; }
            public string passportId { get; set; }
            public string voterId { get; set; }
            public string drivingLicense { get; set; }
            public string nationalIdCard { get; set; }
            public string rationCard { get; set; }
            public string otherId { get; set; }
            public string dob { get; set; }
            public string gender { get; set; }
        }

        public class Addresss
        {
            public string address { get; set; }
            public string state { get; set; }
            public int postal { get; set; }
            public bool postalSpecified { get; set; }
            public string type { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Phone2
        {
            public string countryCode { get; set; }
            public string areaCode { get; set; }
            public string number { get; set; }
            public string phoneNumberExtension { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
            public int typeCode { get; set; }
            public bool typeCodeSpecified { get; set; }
        }

        public class Bureauattributes
        {
            public string creditScore { get; set; }
            public string noOfAccounts { get; set; }
            public string noOfOpenAccounts { get; set; }
            public string noOfPastDue { get; set; }
            public string noOfWritenOff { get; set; }
            public string noOfZeroBal { get; set; }
            public string mostSevereStatus24Mths { get; set; }
            public string totalBalAmt { get; set; }
            public string totalPastDueAmt { get; set; }
            public string totalHighCredit { get; set; }
            public string totalSanctionAmt { get; set; }
            public string totalMthlyPaymentAmt { get; set; }
            public string avgOpenBal { get; set; }
            public string recentAccount { get; set; }
            public string oldestAccount { get; set; }
            public string totalCreditLimit { get; set; }
            public string singleHighestCredit { get; set; }
            public string singleHighestSanctionAmt { get; set; }
            public string singleHighestBal { get; set; }
            public int totalUnsecuredLoans { get; set; }
            public bool totalUnsecuredLoansSpecified { get; set; }
            public int totalUnsecuredBal { get; set; }
            public bool totalUnsecuredBalSpecified { get; set; }
            public int totalUnsecuredPastDueLoans { get; set; }
            public bool totalUnsecuredPastDueLoansSpecified { get; set; }
            public int totalUnsecuredPastDueAmt { get; set; }
            public bool totalUnsecuredPastDueAmtSpecified { get; set; }
            public int totalUnsecuredPastDueBal { get; set; }
            public bool totalUnsecuredPastDueBalSpecified { get; set; }
            public int totalSecuredLoans { get; set; }
            public bool totalSecuredLoansSpecified { get; set; }
            public int totalSecuredBal { get; set; }
            public bool totalSecuredBalSpecified { get; set; }
            public int totalSecuredPastDueLoans { get; set; }
            public bool totalSecuredPastDueLoansSpecified { get; set; }
            public int totalSecuredPastDueAmt { get; set; }
            public bool totalSecuredPastDueAmtSpecified { get; set; }
            public int totalSecuredPastDueBal { get; set; }
            public bool totalSecuredPastDueBalSpecified { get; set; }
            public int overdueAmtMostSevereStatus { get; set; }
            public bool overdueAmtMostSevereStatusSpecified { get; set; }
            public int sumSecuredHighCredit { get; set; }
            public bool sumSecuredHighCreditSpecified { get; set; }
            public int sumUnsecuredHighCredit { get; set; }
            public bool sumUnsecuredHighCreditSpecified { get; set; }
            public int countOfOwnAccounts { get; set; }
            public bool countOfOwnAccountsSpecified { get; set; }
            public int countOfOtherAccounts { get; set; }
            public bool countOfOtherAccountsSpecified { get; set; }
            public int openAutoLoanAccounts { get; set; }
            public bool openAutoLoanAccountsSpecified { get; set; }
            public int openCreditCardAccounts { get; set; }
            public bool openCreditCardAccountsSpecified { get; set; }
            public int openHousingLoanAccounts { get; set; }
            public bool openHousingLoanAccountsSpecified { get; set; }
            public int openPersonalLoanAccounts { get; set; }
            public bool openPersonalLoanAccountsSpecified { get; set; }
            public int openAutoLoanAccountsOwn { get; set; }
            public bool openAutoLoanAccountsOwnSpecified { get; set; }
            public int openCreditCardAccountsOwn { get; set; }
            public bool openCreditCardAccountsOwnSpecified { get; set; }
            public int openHousingLoanAccountsOwn { get; set; }
            public bool openHousingLoanAccountsOwnSpecified { get; set; }
            public int openPersonalLoanAccountsOwn { get; set; }
            public bool openPersonalLoanAccountsOwnSpecified { get; set; }
            public int totalBalOpenAutoLoans { get; set; }
            public bool totalBalOpenAutoLoansSpecified { get; set; }
            public int totalBalOpenCreditCards { get; set; }
            public bool totalBalOpenCreditCardsSpecified { get; set; }
            public int totalBalOpenHousingLoans { get; set; }
            public bool totalBalOpenHousingLoansSpecified { get; set; }
            public int totalBalOpenPersonalLoans { get; set; }
            public bool totalBalOpenPersonalLoansSpecified { get; set; }
            public string ever30Secured { get; set; }
            public int overdueAmtEver30Secured { get; set; }
            public bool overdueAmtEver30SecuredSpecified { get; set; }
            public string ever60DPD { get; set; }
            public int overdueAmtEver60 { get; set; }
            public bool overdueAmtEver60Specified { get; set; }
            public string ever90DPD { get; set; }
            public int overdueAmtEver90 { get; set; }
            public bool overdueAmtEver90Specified { get; set; }
            public int countofLiveLoan3Months { get; set; }
            public bool countofLiveLoan3MonthsSpecified { get; set; }
            public int countofLiveLoan6Months { get; set; }
            public bool countofLiveLoan6MonthsSpecified { get; set; }
            public int countofCloseLoan6Months { get; set; }
            public bool countofCloseLoan6MonthsSpecified { get; set; }
            public int countof30DPD3Months { get; set; }
            public bool countof30DPD3MonthsSpecified { get; set; }
            public int countof30DPD6Months { get; set; }
            public bool countof30DPD6MonthsSpecified { get; set; }
            public int countof0DPD6Months { get; set; }
            public bool countof0DPD6MonthsSpecified { get; set; }
            public int overdueAmoutofLiveLoan { get; set; }
            public bool overdueAmoutofLiveLoanSpecified { get; set; }
        }

        public class Nonbureauattributes
        {
            public string attribute1 { get; set; }
            public string attribute2 { get; set; }
            public string attribute3 { get; set; }
            public string attribute4 { get; set; }
            public string attribute5 { get; set; }
            public string attribute6 { get; set; }
            public string attribute7 { get; set; }
            public string attribute8 { get; set; }
            public string attribute9 { get; set; }
            public string attribute10 { get; set; }
            public string attribute11 { get; set; }
            public string attribute12 { get; set; }
            public string attribute13 { get; set; }
            public string attribute14 { get; set; }
            public string attribute15 { get; set; }
            public string attribute16 { get; set; }
            public string attribute17 { get; set; }
            public string attribute18 { get; set; }
            public string attribute19 { get; set; }
            public string attribute20 { get; set; }
            public string attribute21 { get; set; }
            public string attribute22 { get; set; }
            public string attribute23 { get; set; }
            public string attribute24 { get; set; }
            public string attribute25 { get; set; }
            public string attribute26 { get; set; }
            public string attribute27 { get; set; }
            public string attribute28 { get; set; }
            public string attribute29 { get; set; }
            public string attribute30 { get; set; }
            public string attribute31 { get; set; }
            public string attribute32 { get; set; }
            public string attribute33 { get; set; }
            public string attribute34 { get; set; }
            public string attribute35 { get; set; }
            public string attribute36 { get; set; }
            public string attribute37 { get; set; }
            public string attribute38 { get; set; }
            public string attribute39 { get; set; }
            public string attribute40 { get; set; }
        }

        public class Responsedata
        {
            public string status { get; set; }
            public string desc { get; set; }
            public string ruleVersionId { get; set; }
            public Responseentity[] responseEntities { get; set; }
        }

        public class Responseentity
        {
            public string field1 { get; set; }
            public string field2 { get; set; }
            public string field3 { get; set; }
            public string field4 { get; set; }
            public string field5 { get; set; }
            public string field6 { get; set; }
            public string field7 { get; set; }
            public string field8 { get; set; }
            public string field9 { get; set; }
            public string field10 { get; set; }
        }

        public class Dimensionalvariable
        {
            public int tdA_MESMI_CC_PSDAMT_24 { get; set; }
            public bool tdA_MESMI_CC_PSDAMT_24Specified { get; set; }
            public int tdA_MESME_INS_PSDAMT_24 { get; set; }
            public bool tdA_MESME_INS_PSDAMT_24Specified { get; set; }
            public int tdA_METSU_CC_PSDAMT_3 { get; set; }
            public bool tdA_METSU_CC_PSDAMT_3Specified { get; set; }
            public int tdA_SUM_PF_PSDAMT_3 { get; set; }
            public bool tdA_SUM_PF_PSDAMT_3Specified { get; set; }
        }

        public class Graduationscore
        {
            public Score3 score { get; set; }
            public Scoringelement[] scoringElements { get; set; }
        }

        public class Score3
        {
            public string name { get; set; }
            public string description { get; set; }
            public string value { get; set; }
            public string reasonCode { get; set; }
        }

        public class Scoringelement
        {
            public string code { get; set; }
            public string description { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public string type { get; set; }
        }

        public class Error
        {
            public string errorCode { get; set; }
            public string errorMsg { get; set; }
            public string details { get; set; }
        }

        public class Incomedetail
        {
            public string occupation { get; set; }
            public string monthlyIncome { get; set; }
            public string monthlyExpense { get; set; }
            public string povertyIndex { get; set; }
            public string assetOwnership { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Employmentinfo
        {
            public string employerName { get; set; }
            public string position { get; set; }
            public Phone3 phone { get; set; }
            public Address11 address { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Phone3
        {
            public string countryCode { get; set; }
            public string areaCode { get; set; }
            public string number { get; set; }
            public string phoneNumberExtension { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
            public int typeCode { get; set; }
            public bool typeCodeSpecified { get; set; }
        }

        public class Address11
        {
            public string address { get; set; }
            public string state { get; set; }
            public int postal { get; set; }
            public bool postalSpecified { get; set; }
            public string type { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Enquiry1
        {
            public string institution { get; set; }
            public string date { get; set; }
            public string time { get; set; }
            public string requestPurpose { get; set; }
            public int amount { get; set; }
            public bool amountSpecified { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Accountdetail
        {
            public Additionalmfidetails2 additionalMFIDetails { get; set; }
            public string clientName { get; set; }
            public string accountNumber { get; set; }
            public int currentBalance { get; set; }
            public bool currentBalanceSpecified { get; set; }
            public string institution { get; set; }
            public string accountType1 { get; set; }
            public string ownershipType { get; set; }
            public int balance { get; set; }
            public bool balanceSpecified { get; set; }
            public int pastDueAmount { get; set; }
            public bool pastDueAmountSpecified { get; set; }
            public string datePastDue { get; set; }
            public int disbursedAmount { get; set; }
            public bool disbursedAmountSpecified { get; set; }
            public string loanCategory { get; set; }
            public string loanPurpose { get; set; }
            public int lastPayment { get; set; }
            public bool lastPaymentSpecified { get; set; }
            public int writeOffAmount { get; set; }
            public bool writeOffAmountSpecified { get; set; }
            public string open { get; set; }
            public int sanctionAmount { get; set; }
            public bool sanctionAmountSpecified { get; set; }
            public int highCredit { get; set; }
            public bool highCreditSpecified { get; set; }
            public DateTime lastPaymentDate { get; set; }
            public bool lastPaymentDateSpecified { get; set; }
            public DateTime dateReported { get; set; }
            public bool dateReportedSpecified { get; set; }
            public DateTime dateOpened { get; set; }
            public bool dateOpenedSpecified { get; set; }
            public DateTime dateClosed { get; set; }
            public bool dateClosedSpecified { get; set; }
            public string reason { get; set; }
            public DateTime dateWrittenOff { get; set; }
            public bool dateWrittenOffSpecified { get; set; }
            public string loanCycleID { get; set; }
            public DateTime dateSanctioned { get; set; }
            public bool dateSanctionedSpecified { get; set; }
            public DateTime dateApplied { get; set; }
            public bool dateAppliedSpecified { get; set; }
            public string interestRate { get; set; }
            public int appliedAmount { get; set; }
            public bool appliedAmountSpecified { get; set; }
            public int noOfInstallments { get; set; }
            public bool noOfInstallmentsSpecified { get; set; }
            public string repaymentTenure { get; set; }
            public string disputeCode { get; set; }
            public int installmentAmount { get; set; }
            public bool installmentAmountSpecified { get; set; }
            public Keyperson2 keyPerson { get; set; }
            public Nominee2 nominee { get; set; }
            public string termFrequency { get; set; }
            public int creditLimit { get; set; }
            public bool creditLimitSpecified { get; set; }
            public string collateralValue { get; set; }
            public string collateralType { get; set; }
            public string accountStatus { get; set; }
            public string assetClassification { get; set; }
            public string suitFiledStatus { get; set; }
            public History48months2[] history48Months { get; set; }
            public History24months2[] history24Months { get; set; }
            public string branchIDMFI { get; set; }
            public string kendraIDMFI { get; set; }
            public int daysPastDue { get; set; }
            public bool daysPastDueSpecified { get; set; }
            public string typeOfInsurance { get; set; }
            public int insurancePolicyAmount { get; set; }
            public bool insurancePolicyAmountSpecified { get; set; }
            public int numberOfMeetingsHeld { get; set; }
            public bool numberOfMeetingsHeldSpecified { get; set; }
            public int numberOfMeetingsMissed { get; set; }
            public bool numberOfMeetingsMissedSpecified { get; set; }
            public int maxDaysPastDue { get; set; }
            public bool maxDaysPastDueSpecified { get; set; }
            public string institutionType { get; set; }
            public string typeCode { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public int id { get; set; }
            public bool idSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Additionalmfidetails2
        {
            public string mfiClientFullname { get; set; }
            public string mfidob { get; set; }
            public string mfiGender { get; set; }
            public Mfiidentification2 mfiIdentification { get; set; }
            public Mfiaddress2 mfiAddress { get; set; }
            public Phone4[] phone { get; set; }
            public string memberId { get; set; }
            public int id { get; set; }
            public bool idSpecified { get; set; }
        }

        public class Mfiidentification2
        {
            public string mfiVoterID { get; set; }
            public string mfipanCardID { get; set; }
            public string mfiRationCard { get; set; }
            public string mfiuid { get; set; }
            public string mfiOtherID { get; set; }
        }

        public class Mfiaddress2
        {
            public Additionaladdressdetail2[] additionalAddressDetails { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
        }

        public class Additionaladdressdetail2
        {
            public string mfiAddressline { get; set; }
            public string mfiState { get; set; }
            public string mfiPostalPIN { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
        }

        public class Phone4
        {
            public string countryCode { get; set; }
            public string areaCode { get; set; }
            public string number { get; set; }
            public string phoneNumberExtension { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
            public int typeCode { get; set; }
            public bool typeCodeSpecified { get; set; }
        }

        public class Keyperson2
        {
            public string name { get; set; }
            public string relationType { get; set; }
        }

        public class Nominee2
        {
            public string name { get; set; }
            public string relationType { get; set; }
        }

        public class History48months2
        {
            public string paymentStatus { get; set; }
            public string suitFiledStatus { get; set; }
            public string assetClassificationStatus { get; set; }
            public string key { get; set; }
        }

        public class History24months2
        {
            public string paymentStatus { get; set; }
            public string suitFiledStatus { get; set; }
            public string assetClassificationStatus { get; set; }
            public string key { get; set; }
        }

        public class Grpballoansaccountdetail
        {
            public Additionalmfidetails3 additionalMFIDetails { get; set; }
            public string clientName { get; set; }
            public string accountNumber { get; set; }
            public int currentBalance { get; set; }
            public bool currentBalanceSpecified { get; set; }
            public string institution { get; set; }
            public string accountType1 { get; set; }
            public string ownershipType { get; set; }
            public int balance { get; set; }
            public bool balanceSpecified { get; set; }
            public int pastDueAmount { get; set; }
            public bool pastDueAmountSpecified { get; set; }
            public string datePastDue { get; set; }
            public int disbursedAmount { get; set; }
            public bool disbursedAmountSpecified { get; set; }
            public string loanCategory { get; set; }
            public string loanPurpose { get; set; }
            public int lastPayment { get; set; }
            public bool lastPaymentSpecified { get; set; }
            public int writeOffAmount { get; set; }
            public bool writeOffAmountSpecified { get; set; }
            public string open { get; set; }
            public int sanctionAmount { get; set; }
            public bool sanctionAmountSpecified { get; set; }
            public int highCredit { get; set; }
            public bool highCreditSpecified { get; set; }
            public DateTime lastPaymentDate { get; set; }
            public bool lastPaymentDateSpecified { get; set; }
            public DateTime dateReported { get; set; }
            public bool dateReportedSpecified { get; set; }
            public DateTime dateOpened { get; set; }
            public bool dateOpenedSpecified { get; set; }
            public DateTime dateClosed { get; set; }
            public bool dateClosedSpecified { get; set; }
            public string reason { get; set; }
            public DateTime dateWrittenOff { get; set; }
            public bool dateWrittenOffSpecified { get; set; }
            public string loanCycleID { get; set; }
            public DateTime dateSanctioned { get; set; }
            public bool dateSanctionedSpecified { get; set; }
            public DateTime dateApplied { get; set; }
            public bool dateAppliedSpecified { get; set; }
            public string interestRate { get; set; }
            public int appliedAmount { get; set; }
            public bool appliedAmountSpecified { get; set; }
            public int noOfInstallments { get; set; }
            public bool noOfInstallmentsSpecified { get; set; }
            public string repaymentTenure { get; set; }
            public string disputeCode { get; set; }
            public int installmentAmount { get; set; }
            public bool installmentAmountSpecified { get; set; }
            public Keyperson3 keyPerson { get; set; }
            public Nominee3 nominee { get; set; }
            public string termFrequency { get; set; }
            public int creditLimit { get; set; }
            public bool creditLimitSpecified { get; set; }
            public string collateralValue { get; set; }
            public string collateralType { get; set; }
            public string accountStatus { get; set; }
            public string assetClassification { get; set; }
            public string suitFiledStatus { get; set; }
            public History48months3[] history48Months { get; set; }
            public History24months3[] history24Months { get; set; }
            public string branchIDMFI { get; set; }
            public string kendraIDMFI { get; set; }
            public int daysPastDue { get; set; }
            public bool daysPastDueSpecified { get; set; }
            public string typeOfInsurance { get; set; }
            public int insurancePolicyAmount { get; set; }
            public bool insurancePolicyAmountSpecified { get; set; }
            public int numberOfMeetingsHeld { get; set; }
            public bool numberOfMeetingsHeldSpecified { get; set; }
            public int numberOfMeetingsMissed { get; set; }
            public bool numberOfMeetingsMissedSpecified { get; set; }
            public int maxDaysPastDue { get; set; }
            public bool maxDaysPastDueSpecified { get; set; }
            public string institutionType { get; set; }
            public string typeCode { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public int id { get; set; }
            public bool idSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Additionalmfidetails3
        {
            public string mfiClientFullname { get; set; }
            public string mfidob { get; set; }
            public string mfiGender { get; set; }
            public Mfiidentification3 mfiIdentification { get; set; }
            public Mfiaddress3 mfiAddress { get; set; }
            public Phone5[] phone { get; set; }
            public string memberId { get; set; }
            public int id { get; set; }
            public bool idSpecified { get; set; }
        }

        public class Mfiidentification3
        {
            public string mfiVoterID { get; set; }
            public string mfipanCardID { get; set; }
            public string mfiRationCard { get; set; }
            public string mfiuid { get; set; }
            public string mfiOtherID { get; set; }
        }

        public class Mfiaddress3
        {
            public Additionaladdressdetail3[] additionalAddressDetails { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
        }

        public class Additionaladdressdetail3
        {
            public string mfiAddressline { get; set; }
            public string mfiState { get; set; }
            public string mfiPostalPIN { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
        }

        public class Phone5
        {
            public string countryCode { get; set; }
            public string areaCode { get; set; }
            public string number { get; set; }
            public string phoneNumberExtension { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
            public int typeCode { get; set; }
            public bool typeCodeSpecified { get; set; }
        }

        public class Keyperson3
        {
            public string name { get; set; }
            public string relationType { get; set; }
        }

        public class Nominee3
        {
            public string name { get; set; }
            public string relationType { get; set; }
        }

        public class History48months3
        {
            public string paymentStatus { get; set; }
            public string suitFiledStatus { get; set; }
            public string assetClassificationStatus { get; set; }
            public string key { get; set; }
        }

        public class History24months3
        {
            public string paymentStatus { get; set; }
            public string suitFiledStatus { get; set; }
            public string assetClassificationStatus { get; set; }
            public string key { get; set; }
        }

        public class Groupcreditsummary
        {
            public string institution { get; set; }
            public int currentBalance { get; set; }
            public bool currentBalanceSpecified { get; set; }
            public string status { get; set; }
            public DateTime dateReported { get; set; }
            public bool dateReportedSpecified { get; set; }
            public int noOfMembers { get; set; }
            public bool noOfMembersSpecified { get; set; }
            public int pastDueAmount { get; set; }
            public bool pastDueAmountSpecified { get; set; }
            public int sanctionAmount { get; set; }
            public bool sanctionAmountSpecified { get; set; }
            public DateTime dateOpened { get; set; }
            public bool dateOpenedSpecified { get; set; }
            public string accountNo { get; set; }
            public int membersPastDue { get; set; }
            public bool membersPastDueSpecified { get; set; }
            public int writeOffAmount { get; set; }
            public bool writeOffAmountSpecified { get; set; }
            public DateTime writeOffDate { get; set; }
            public bool writeOffDateSpecified { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public DateTime reportedDate { get; set; }
            public bool reportedDateSpecified { get; set; }
        }

        public class Scoringelement1
        {
            public string code { get; set; }
            public string description { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public string type { get; set; }
        }

        public class Consumerdispute
        {
            public Disputedetail[] disputeDetails { get; set; }
            public string createdDate { get; set; }
            public string status { get; set; }
        }

        public class Disputedetail
        {
            public string accNum { get; set; }
            public string disputeComments { get; set; }
            public string status { get; set; }
            public DateTime resolvedDate { get; set; }
            public bool resolvedDateSpecified { get; set; }
            public string type { get; set; }
        }

        public class Scoredetail
        {
            public string name { get; set; }
            public string version { get; set; }
            public string type { get; set; }
            public string value { get; set; }
            public string description { get; set; }
            public Scoringelement2[] scoringElements { get; set; }
            public Scoreattribute[] scoreAttributes { get; set; }
            public string seq { get; set; }
        }

        public class Scoringelement2
        {
            public string code { get; set; }
            public string description { get; set; }
            public int seq { get; set; }
            public bool seqSpecified { get; set; }
            public string type { get; set; }
        }

        public class Scoreattribute
        {
            public string attributeId { get; set; }
            public string attributeDesc { get; set; }
            public string value { get; set; }
            public string seq { get; set; }
        }

        public class Decision
        {
            public string ruleId { get; set; }
            public string ruleDesc { get; set; }
            public string value { get; set; }
            public string seq { get; set; }
        }

        public class Prattribute
        {
            public string attributeId { get; set; }
            public string attributeDesc { get; set; }
            public string value { get; set; }
            public string seq { get; set; }
        }

        public class Score4
        {
            public string type { get; set; }
            public string version { get; set; }
            public string seq { get; set; }
        }

        public class Externalrequestparam
        {
            public string type { get; set; }
            public string key { get; set; }
            public string value { get; set; }
            public string seq { get; set; }
        }

        public class Externalrespons
        {
            public string type { get; set; }
            public string response { get; set; }
            public string seq { get; set; }
        }

    
}
