using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Properties
{
    public class CustDataProperties
    {
        [JsonProperty("custId")]
        public string Cust_Id { get; set; }
        [JsonProperty("customerType")]
        public string Customer_Type { get; set; }

        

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
    }
    public class CustomerAddress
    {
        [JsonProperty("custId")]
        public string Cust_Id { get; set; }
        [JsonProperty("addressId")]
        public int Address_Id { get; set; }
        [JsonProperty("addressType")]
        public int Address_Type { get; set; }
        [JsonProperty("country")]
        public int Country { get; set; }
        [JsonProperty("houseName")]
        public string House_Name { get; set; }
        [JsonProperty("addressLine2")]
        public string Address_Line_2 { get; set; }
        [JsonProperty("addressLine3")]
        public string Address_Line_3 { get; set; }
        [JsonProperty("addressLine4")]
        public string Address_Line_4 { get; set; }
        [JsonProperty("pincode")]
        public int Pincode { get; set; }
        [JsonProperty("stateId")]
        public int State_Id { get; set; }
        [JsonProperty("districtId")]
        public int District_Id { get; set; }
        [JsonProperty("durationCurrentAddress")]
        public int Duration_At_Current_Address { get; set; }
        [JsonProperty("durationCurrentCity")]
        public int Duration_At_Current_City { get; set; }
        [JsonProperty("mobilePhone")]
        public string Mobile_Phone { get; set; }
        [JsonProperty("isPrimaryAddress")]
        public string Is_Primary_Address { get; set; }
        [JsonProperty("addressTypeDescr")]
        public string Address_Type_Descr { get; set; }
        [JsonProperty("stateName")]
        public string State_Name { get; set; }
        [JsonProperty("districtName")]
        public string District_Name { get; set; }
        [JsonProperty("postOffice")]
        public string Post_Office { get; set; }
        [JsonProperty("countryName")]
        public string Country_Name { get; set; }
        [JsonProperty("zipcodeId")]
        public int Zipcode_Id { get; set; }
        [JsonProperty("equifaxCode")]
        public int Equifax_Code { get; set; }
        [JsonProperty("ResidenceType")]
        public int Residence_Type { get; set; }
        [JsonProperty("ExistCustID")]
        public string EXISTING_CUST_ID { get; set; }
        [JsonProperty("ResidenceDes")]
        public string ResidenceDes { get; set; }
    }
    public class CustomerIdentity
    {
        [JsonProperty("custId")]
        public string Cust_Id { get; set; }
        [JsonProperty("identityId")]
        public int Identity_Id { get; set; }
        [JsonProperty("identityType")]
        public int Identity_Type { get; set; }
        [JsonProperty("identityNo")]
        public string Identity_No { get; set; }
        [JsonProperty("issueDate")]
        public DateTime Issue_Date { get; set; }
        [JsonProperty("expiryDate")]
        public DateTime Expiry_Date { get; set; }
        [JsonProperty("countryId")]
        public int Country_Id { get; set; }
        [JsonProperty("documentId")]
        public int Document_Id { get; set; }
        [JsonProperty("countryName")]
        public string Country_Name { get; set; }
        [JsonProperty("identityTypeDescr")]
        public string Identity_Type_Descr { get; set; }
        [JsonProperty("ExistCustID")]
        public string EXISTING_CUST_ID { get; set; }
    }
    public class Customers
    {
        [JsonProperty("custId")]
        public string Cust_Id { get; set; }
        [JsonProperty("customerType")]
        public string Customer_Type { get; set; }
        [JsonProperty("preName")]
        public string Prename { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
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
        [JsonProperty("gaurdianName")]
        public string Guardian_Name { get; set; }
        [JsonProperty("maidenPreName")]
        public string Maiden_Pre_Name { get; set; }
        [JsonProperty("maidenFirstName")]
        public string Maiden_First_Name { get; set; }
        [JsonProperty("maidentMiddleName")]
        public string Maiden_Middle_Name { get; set; }
        [JsonProperty("maidenLastName")]
        public string Maiden_Last_Name { get; set; }
        [JsonProperty("dob")]
        public DateTime Dob { get; set; }
        [JsonProperty("birthPlace")]
        public string Birth_Place { get; set; }
        [JsonProperty("maritalStatus")]
        public string Marital_Status { get; set; }
        [JsonProperty("constitutionName")]
        public string Constitution_Name { get; set; }
        [JsonProperty("countryName")]
        public string Country_Name { get; set; }
        [JsonProperty("residentName")]
        public string Resident_Name { get; set; }
        [JsonProperty("caste")]
        public string Caste { get; set; }
        [JsonProperty("customerSegment")]
        public string Customer_Segment { get; set; }
        [JsonProperty("religion")]
        public string Religion { get; set; }
        [JsonProperty("groupName")]
        public string Group_Name { get; set; }
        [JsonProperty("disability")]
        public string Disability { get; set; }
        [JsonProperty("customerProfile")]
        public string Customer_Profile { get; set; }
        [JsonProperty("primaryPhone")]
        public string Primary_Phone { get; set; }
        [JsonProperty("mobilePhone")]
        public string Mobile_Phone { get; set; }
        [JsonProperty("primaryEmailId")]
        public string Primary_Email_Id { get; set; }
        [JsonProperty("officialEmailId")]
        public string Official_Email_Id { get; set; }
        [JsonProperty("createDate")]
        public DateTime Created_Date { get; set; }
        [JsonProperty("houseName")]
        public string House_Name { get; set; }
        [JsonProperty("addressLine2")]
        public string Address_Line_2 { get; set; }
        [JsonProperty("addressLine3")]
        public string Address_Line_3 { get; set; }
        [JsonProperty("addressLine4")]
        public string Address_Line_4 { get; set; }
        [JsonProperty("addressTypeDescr")]
        public string Address_Type_Descr { get; set; }
        [JsonProperty("stateName")]
        public string State_Name { get; set; }
        [JsonProperty("districtName")]
        public string District_Name { get; set; }
        [JsonProperty("postOffice")]
        public string Post_Office { get; set; }
        [JsonProperty("pincode")]
        public int Pincode { get; set; }
        [JsonProperty("primaryAddressCountry")]
        public string Primary_Address_Country { get; set; }
        [JsonProperty("zipcodeId")]
        public int Zipcode_Id { get; set; }
        [JsonProperty("alternateContactNo")]
        public string Alt_ContactNo { get; set; }
        [JsonProperty("facebookId")]
        public string FaceBook_Id { get; set; }
        [JsonProperty("whatsappNo")]
        public string Whatsapp_No { get; set; }
    }
}
