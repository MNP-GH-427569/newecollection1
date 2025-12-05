using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPI.V1.Models.Request;
using Newtonsoft.Json;

namespace LMSAPI.V1.Models.Properties
{
    public class DSADSEProperties
    {
        
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

     
        [JsonProperty("DSAId")]
        public int DSA_ID { get; set; }

       
        [JsonProperty("DSACode")]
        public string DSA_CODE { get; set; }

       
        [JsonProperty("DSAName")]
        public string DSA_NAME { get; set; }


        [JsonProperty("ValidDate")]
        public DateTime VALID_DATE { get; set; }


        [JsonProperty("Address")]
        public string ADDRESS { get; set; }


        [JsonProperty("ContactNo")]
        public string CONTACTNO { get; set; }


        [JsonProperty("EmailID")]
        public string EMAILID { get; set; }


        [JsonProperty("PANNo")]
        public string PANNO { get; set; }

        
        [JsonProperty("GstTypeID")]
        public int GST_TYPE { get; set; }


        [JsonProperty("GSTNo")]
        public string GSTNO { get; set; }


       
        [JsonProperty("IdentityTypeID")]
        public int IDENTITY_TYPE_ID { get; set; }


        
        [JsonProperty("IdentityNo")]
        public string IDENTITY_NO { get; set; }


        [JsonProperty("GLAccountNo")]
        public int GL_ACCOUNT_NO { get; set; }

        [JsonProperty("AGENTTYPE")]
        public int AGENT_TYPE { get; set; }
      
        [JsonProperty("AGENTID")]
        public int AGENT_ID { get; set; }

        [JsonProperty("LIMIT")]
        public decimal LIMIT { get; set; }
        

        [JsonProperty("SubAccNo")]
        public int SUB_ACC_NO { get; set; }

             
       
       public List<DealerBranchRequest> BRANCH_DETAILS { get; set; }

       
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }

        [JsonProperty("IncentivePer")]
        public decimal incentiveper { get; set; }
        [JsonProperty("Pincode")]
        public int pincode { get; set; }
        [JsonProperty("ZIPCODE_ID")]
        public int zipcodeid { get; set; }
        [JsonProperty("CountryID")]
        public int COUNTRY_ID { get; set; }

        [JsonProperty("StateID")]
        public int STATE_ID { get; set; }

        [JsonProperty("DistrictID")]
        public int DISTRICT_ID { get; set; }
    }
    public class DsaBranchProperties
    {
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("BranchName")]
        public string BRANCH_NAME { get; set; }
    }
    public class DsaAgentProperties
    {
        [JsonProperty("AgentID")]
        public int Agent_TYPE { get; set; }
        [JsonProperty("AgentName")]
        public string Agent_ID { get; set; }
    }
}
