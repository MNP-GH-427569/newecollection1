using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPI.V1.Models.Properties
{
    public class ServiceCustLoanProperties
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

        [JsonProperty("CUSTOMER_TYPE")]
        public string CUSTOMER_TYPE { get; set; }

        [JsonProperty("APPLICANT_TYPE")]
        public string APPLICANT_TYPE { get; set; }

        [JsonProperty("PRIMARY_EMAIL_ID")]
        public string PRIMARY_EMAIL_ID { get; set; }
        [JsonProperty("ALTERNATE_PHONE")]
        public string ALTERNATE_PHONE { get; set; }


        [JsonProperty("ApplicationId")]
        public string application_id { get; set; }
        public decimal Net_Outstanding { get; set; }
        public string Maturity_Date { get; set; }
        [JsonProperty("LoanStatus")]
        public string LoanStatus { get; set; }
        public decimal DISBURSED_AMOUNT { get; set; }
       public decimal ACCOUNTING_IRR { get; set; }
        [JsonProperty("INSTALLMENT_AMOUNT")]
        public int INSTALLMENT_AMOUNT { get; set; }
        public string product_name { get; set; }



        [JsonProperty("COUNTRY")]
        public int COUNTRY { get; set; }

        [JsonProperty("HOUSE_NAME")]
        public string HOUSE_NAME { get; set; }

        [JsonProperty("ADDRESS_LINE_2")]
        public string ADDRESS_LINE_2 { get; set; }

        [JsonProperty("ADDRESS_LINE_3")]
        public string ADDRESS_LINE_3 { get; set; }

        [JsonProperty("ADDRESS_LINE_4")]
        public string ADDRESS_LINE_4 { get; set; }

        [JsonProperty("PINCODE")]
        public int PINCODE { get; set; }



        [JsonProperty("Data")]
        public byte[] Data { get; set; }


        [JsonProperty("Type")]
        public string Type { get; set; }
    }



    public class SOALoanDetailsProperties
    {

        [JsonProperty("data1")]
        public string data1 { get; set; }

        [JsonProperty("data2")]
        public string data2 { get; set; }
        [JsonProperty("data3")]
        public string data3 { get; set; }

        [JsonProperty("data4")]
        public string data4 { get; set; }
    }


    public class SOALoanDataProperties
    {

        [JsonProperty("datas")]
        public string datas { get; set; }

        
        
    }



    public class CustomerAddressDetailsProperties
    {
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("LoanId")]
        public string LOAN_ID { get; set; }


        [JsonProperty("BranchName")]
        public string BRANCH_NAME { get; set; }

        [JsonProperty("CustomerID")]
        public string CUSTOMER_ID { get; set; }

        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }
        [JsonProperty("PrimaryPhone")]
        public string PRIMARY_PHONE { get; set; }
        [JsonProperty("ALTERNATE_PHONE")]
        public string MOBILE_PHONE { get; set; }

        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }
        [JsonProperty("LoanDate")]
        public DateTime LOAN_DATE { get; set; }
       
        [JsonProperty("Tenure")]
        public decimal TENURE { get; set; }
        [JsonProperty("InterestRate")]
        public decimal INTEREST_RATE { get; set; }

        [JsonProperty("EMI_STATUS")]
        public int EMI_STATUS { get; set; }

        [JsonProperty("CUSTOMER_TYPE")]
        public string CUSTOMER_TYPE { get; set; }

        [JsonProperty("APPLICANT_TYPE")]
        public string APPLICANT_TYPE { get; set; }

        

        [JsonProperty("ApplicationId")]
        public string application_id { get; set; }
        public string Maturity_Date { get; set; }
        [JsonProperty("LoanStatus")]
        public string LoanStatus { get; set; }
        public decimal DISBURSED_AMOUNT { get; set; }

        [JsonProperty("COUNTRY")]
        public int COUNTRY { get; set; }

        [JsonProperty("ADDRESS_ID")]
        public int ADDRESS_ID { get; set; }

        [JsonProperty("ADDRESS_TYPE")]
        public int ADDRESS_TYPE { get; set; }

        
        [JsonProperty("HOUSE_NAME")]
        public string HOUSE_NAME { get; set; }

        [JsonProperty("ADDRESS_LINE_2")]
        public string ADDRESS_LINE_2 { get; set; }

        [JsonProperty("ADDRESS_LINE_3")]
        public string ADDRESS_LINE_3 { get; set; }

        [JsonProperty("ADDRESS_LINE_4")]
        public string ADDRESS_LINE_4 { get; set; }

        [JsonProperty("RESIDENCE_TYPE")]
        public int RESIDENCE_TYPE { get; set; }

        [JsonProperty("DISTRICT_ID")]
        public int DISTRICT_ID { get; set; }


        [JsonProperty("STATE_ID")]
        public int STATE_ID { get; set; }



        [JsonProperty("ZIPCODE_ID")]
        public int ZIPCODE_ID { get; set; }

        [JsonProperty("PINCODE")]
        public int PINCODE { get; set; }
    }


    public class GetCustomerAddressUpdateProperties
    {

        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }

        [JsonProperty("PrimaryPhone")]
        public string PRIMARY_PHONE { get; set; }
        [JsonProperty("ALTERNATE_PHONE")]
        public string MOBILE_PHONE { get; set; }

        [JsonProperty("COUNTRY")]
        public int COUNTRY { get; set; }

        [JsonProperty("ADDRESS_TYPE")]
        public int ADDRESS_TYPE { get; set; }


        [JsonProperty("HOUSE_NAME")]
        public string HOUSE_NAME { get; set; }

        [JsonProperty("ADDRESS_LINE_2")]
        public string ADDRESS_LINE_2 { get; set; }

        [JsonProperty("ADDRESS_LINE_3")]
        public string ADDRESS_LINE_3 { get; set; }



        [JsonProperty("DISTRICT_ID")]
        public int DISTRICT_ID { get; set; }


        [JsonProperty("STATE_ID")]
        public int STATE_ID { get; set; }

        [JsonProperty("PINCODE")]
        public int PINCODE { get; set; }

    }


    public class GetCommunicationBlk_UnblkProperties
    {
        [JsonProperty("LOAN_ID")]
        public string LOAN_ID { get; set; }

        [JsonProperty("CUSTOMER_NAME")]
        public string CUSTOMER_NAME { get; set; }

        [JsonProperty("ACTION")]
        public string ACTION { get; set; }

        [JsonProperty("COMMUNICATION_TYPE")]
        public string COMMUNICATION_TYPE { get; set; }

        [JsonProperty("REASON")]
        public string REASON { get; set; }

        [JsonProperty("REMARKS")]
        public string REMARKS { get; set; }

        [JsonProperty("ENTERED_BY")]
        public string ENTERED_BY { get; set; }
    }


    public class GetCustomerDetailsProperties
    {
        [JsonProperty("custId")]
        public string Cust_Id { get; set; }
        [JsonProperty("customerType")]
        public string Customer_Type { get; set; }

        [JsonProperty("APPLICANT_TYPE")]
        public string APPLICANT_TYPE { get; set; }

        [JsonProperty("ACCOUNT_TYPE")]
        public int ACCOUNT_TYPE { get; set; }

        [JsonProperty("preName")]
        public int Pre_Name { get; set; }
        [JsonProperty("firstName")]
        public string First_Name { get; set; }
        [JsonProperty("middleName")]
        public string Middle_Name { get; set; }
        [JsonProperty("lastName")]
        public string Last_Name { get; set; }
        [JsonProperty("aliasName")]
        public string Alias_Name { get; set; }
        [JsonProperty("gender")]
        public string Gender { get; set; }
        [JsonProperty("photoId")]
        public int Photo_Id { get; set; }
        [JsonProperty("mothersMaidenName")]
        public string Mothers_Maiden_Name { get; set; }
        [JsonProperty("guardianName")]
        public string Guardian_Name { get; set; }
        [JsonProperty("maidenPreName")]
        public int Maiden_Pre_Name { get; set; }
        [JsonProperty("maidenFirstName")]
        public string Maiden_First_Name { get; set; }
        [JsonProperty("maidenMiddleName")]
        public string Maiden_Middle_Name { get; set; }
        [JsonProperty("maidenLastName")]
        public string Maiden_Last_Name { get; set; }
        [JsonProperty("dob")]
        public DateTime Dob { get; set; }
        [JsonProperty("birthPlace")]
        public string Birth_Place { get; set; }
        [JsonProperty("maritalStatus")]
        public int Marital_Status { get; set; }
        [JsonProperty("constitutionId")]
        public int Constitution_Id { get; set; }
        [JsonProperty("countryId")]
        public int Country_Id { get; set; }
        [JsonProperty("StateID")]
        public int State_ID { get; set; }
        [JsonProperty("DistrictID")]
        public int District_ID { get; set; }
        [JsonProperty("residentType")]
        public int Resident_Type { get; set; }
        [JsonProperty("caste")]
        public int Caste { get; set; }
        [JsonProperty("segmentId")]
        public int Segment_Id { get; set; }
        [JsonProperty("religion")]
        public int Religion { get; set; }
        [JsonProperty("groupName")]
        public string Group_Name { get; set; }
        [JsonProperty("disabilityFlag")]
        public string Disability_Flag { get; set; }
        [JsonProperty("applicantProfile")]
        public int Applicant_Profile { get; set; }
        [JsonProperty("primaryPhone")]
        public string Primary_Phone { get; set; }
        [JsonProperty("mobilePhone")]
        public string Mobile_Phone { get; set; }
        [JsonProperty("primaryEmailId")]
        public string Primary_Email_Id { get; set; }
        [JsonProperty("officialEmailId")]
        public string Official_Email_Id { get; set; }
        [JsonProperty("enterBy")]
        public string Enter_By { get; set; }
        [JsonProperty("enterDate")]
        public DateTime Enter_Date { get; set; }
        [JsonProperty("modifiedBy")]
        public string Modified_By { get; set; }
        [JsonProperty("modifiedDate")]
        public DateTime Modified_Date { get; set; }
        [JsonProperty("maritalStatusDescr")]
        public string Marital_Status_Descr { get; set; }

        [JsonProperty("occupationId")]
        public int Occupation_Id { get; set; }
        [JsonProperty("fatherPreName")]
        public int Father_Pre_Name { get; set; }
        [JsonProperty("fatherName")]
        public string Father_Name { get; set; }
        [JsonProperty("spousePreName")]
        public int Spouse_Pre_Name { get; set; }
        [JsonProperty("spouseName")]
        public string Spouse_Name { get; set; }
        [JsonProperty("citizenship")]
        public int Citizenship { get; set; }
        [JsonProperty("alternateAddressFlag")]
        public string Alt_Address_Flag { get; set; }
        [JsonProperty("sourceId")]
        public int Source_Id { get; set; }
        [JsonProperty("alternateContactNo")]
        public string Alt_ContactNo { get; set; }
        [JsonProperty("facebookId")]
        public string FaceBook_Id { get; set; }
        [JsonProperty("whatsappNo")]
        public string Whatsapp_No { get; set; }
        [JsonProperty("empCode")]
        public int Emp_Code { get; set; }
        [JsonProperty("ExistCustID")]
        public string EXISTING_CUST_ID { get; set; }
        [JsonProperty("Occupation")]
        public string occupation { get; set; }
        [JsonProperty("Religiondes")]
        public string Religiondes { get; set; }
        [JsonProperty("Castedes")]
        public string Castedes { get; set; }
        [JsonProperty("FatherPreName")]
        public string fatherpre { get; set; }


        [JsonProperty("IDENTITY_TYPE")]
        public int IDENTITY_TYPE { get; set; }
        [JsonProperty("IDENTITY_NO")]
        public string IDENTITY_NO { get; set; }
        [JsonProperty("ISSUE_DATE")]
        public DateTime ISSUE_DATE { get; set; }
        [JsonProperty("EXPIRY_DATE")]
        public DateTime EXPIRY_DATE { get; set; }



    }



    public class GetCommunicationUpdateProperties
    {
        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }

        [JsonProperty("PRIMARY_EMAIL_ID")]
        public string PRIMARY_EMAIL_ID { get; set; }

        [JsonProperty("PRIMARY_PHONE")]
        public string PRIMARY_PHONE { get; set; }

        [JsonProperty("MOBILE_PHONE")]
        public string MOBILE_PHONE { get; set; }


    }


    public class GetCustomerUpdatedDetailsProperties
    {
        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }

        [JsonProperty("FIRST_NAME")]
        public string FIRST_NAME { get; set; }

        [JsonProperty("LAST_NAME")]
        public string LAST_NAME { get; set; }

        [JsonProperty("NAME")]
        public string NAME { get; set; }

    }

    public class GetAllStatusResponseProperties2
    {
        [JsonProperty("CUSTOMER_UPDATE_STATUS")]
        public string CUSTOMER_UPDATE_STATUS { get; set; }

        [JsonProperty("COMMUNICATION_UPDATE_STATUS")]
        public string COMMUNICATION_UPDATE_STATUS { get; set; }

        [JsonProperty("ADDRESS_UPDATE_STATUS")]
        public string ADDRESS_UPDATE_STATUS { get; set; }
    }

    public class GetBlkUnblkReportProperties
    {


        [JsonProperty("LOAN_ID")]
        public string LOAN_ID { get; set; }

        [JsonProperty("CUSTOMER_NAME")]
        public string CUSTOMER_NAME { get; set; }

        [JsonProperty("ACTION")]
        public string ACTION { get; set; }

        [JsonProperty("COMMUNICATION_TYPE")]
        public string COMMUNICATION_TYPE { get; set; }

        [JsonProperty("REASON")]
        public string REASON { get; set; }

        [JsonProperty("REMARKS")]
        public string REMARKS { get; set; }

        [JsonProperty("COM_BLK_UNBLK_STATUS")]
        public string COM_BLK_UNBLK_STATUS { get; set; }

        [JsonProperty("ENTERED_BY")]
        public string ENTERED_BY { get; set; }

        [JsonProperty("ENTERED_DATE")]
        public string ENTERED_DATE { get; set; }

        [JsonProperty("AUTHORIZED_BY")]
        public string AUTHORIZED_BY { get; set; }

        [JsonProperty("AUTHORIZED_DATE")]
        public string AUTHORIZED_DATE { get; set; }



    }

    public class GetInstChargeDetailsProperties
    {
        [JsonProperty("TRANSACTION_DATE")]

        public DateTime TRANSACTION_DATE { get; set; }

        [JsonProperty("DUE_AMOUNT")]

        public decimal DUE_AMOUNT { get; set; }

        [JsonProperty("PAID_AMOUNT")]

        public decimal PAID_AMOUNT { get; set; }

        [JsonProperty("OUTSTANDING_AMOUNT")]

        public decimal OUTSTANDING_AMOUNT { get; set; }


    }

    public class GetInstChargeDetailsProperties2
    {
        [JsonProperty("TRANSACTION_DATE")]

        public DateTime TRANSACTION_DATE { get; set; }

        [JsonProperty("DESCRIPTION")]

        public string DESCRIPTION { get; set; }


        [JsonProperty("DUE_AMOUNT")]

        public decimal DUE_AMOUNT { get; set; }

        [JsonProperty("PAID_AMOUNT")]

        public decimal PAID_AMOUNT { get; set; }

        [JsonProperty("OUTSTANDING_AMOUNT")]

        public decimal OUTSTANDING_AMOUNT { get; set; }


    }
    public class GetEmployeeDetailsProperties
    {
        [JsonProperty("LOAN_ID")]

        public string LOAN_ID { get; set; }

        [JsonProperty("EMP_CODE")]

        public string EMP_CODE { get; set; }

        [JsonProperty("EMP_NAME")]

        public string EMP_NAME { get; set; }
    }

    public class PaymentViewerProperties
    {
        [JsonProperty("DATA")]

        public string DATA { get; set; }
    }
}
