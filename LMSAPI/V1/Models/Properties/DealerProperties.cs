using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPI.V1.Models.Properties
{
    public class DealerProperties
    {
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("DealerID")]
        public int DEALER_ID { get; set; }       
        [JsonProperty("DealerName")]
        public string DEALER_NAME { get; set; }
        [JsonProperty("DealerTypeID")]
        public int DEALER_TYPE { get; set; }
        [JsonProperty("VAPCategoryID")]
        public int VAP_CATEGORY_ID { get; set; }
        [JsonProperty("Address")]
        public string ADDRESS { get; set; }
        [JsonProperty("PhoneNo")]
        public string PHONENO { get; set; }
        [JsonProperty("MobileNo")]
        public string MOBILENO { get; set; }
        [JsonProperty("EmailID")]
        public string EMAILID { get; set; }
        [JsonProperty("PANNo")]
        public string PANNO { get; set; }
        [JsonProperty("GstTypeID")]
        public int GST_TYPE { get; set; }
        [JsonProperty("GSTNo")]
        public string GSTNO { get; set; }
        [JsonProperty("CountryID")]
        public int COUNTRY_ID { get; set; }
        [JsonProperty("StateID")]
        public int STATE_ID { get; set; }
        [JsonProperty("DistrictID")]
        public int DISTRICT_ID { get; set; }      
        [JsonProperty("BankID")]
        public int BANK_ID { get; set; }
        [JsonProperty("BankBranchID")]
        public int BANK_BRANCH { get; set; }
        [JsonProperty("AccountNo")]
        public string ACCOUNT_NO { get; set; }
        [JsonProperty("GLAccountNo")]
        public int GL_ACCOUNT_NO { get; set; }
        [JsonProperty("SubAccNo")]
        public int SUB_ACC_NO { get; set; }
        [JsonProperty("RegistrationNo")]
        public string REGISTRATION_NO { get; set; }
        
      
        [JsonProperty("AccountTypeID")]
        public int ACCOUNT_TYPE_ID { get; set; }         
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }        
        [JsonProperty("VapCategory")]
        public string VAP_CATEGORY { get; set; }
        [JsonProperty("gstType")]
        public string GSTTYPE { get; set; }
        [JsonProperty("DealerType")]
        public string DEALERTYPE { get; set; }
        [JsonProperty("CountryName")]
        public string COUNTRY_NAME { get; set; }
        [JsonProperty("StateName")]
        public string STATE_NAME { get; set; }
        [JsonProperty("DistrictName")]
        public string DISTRICT_NAME { get; set; }
        [JsonProperty("BankName")]
        public string BANK_NAME { get; set; }
        [JsonProperty("BankBranch")]
        public string BANKBRANCH { get; set; }

        [JsonProperty("IFSCcode")]
        public string ifsc_code { get; set; }

        [JsonProperty("AccountHolderName")]
        public string ACCOUNT_HOLDER_NAME { get; set; }


        [JsonProperty("PANHolderName")]
        public string PAN_HOLDER_NAME { get; set; }
        [JsonProperty("Pincode")]
        public int PINCODE { get; set; }
        [JsonProperty("ZipcodeID")]
        public int ZIPCODE_ID { get; set; }

        [JsonProperty("ProductId")]
        public string ProductId { get; set; }

        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }

        [JsonProperty("image_id")]
        public int image_id { get; set; }
    }
    public class dealerNameProperties
    {
        [JsonProperty("DealerID")]
        public int DEALER_ID { get; set; }
        [JsonProperty("DealerName")]
        public string DEALER_NAME { get; set; }
    }
}
