using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class CustomerGroupProperties
    {
     
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

     
        [JsonProperty("GroupCode")]
        public string GROUP_CODE { get; set; }

      
        [JsonProperty("GroupDescription")]
        public string GROUP_DESCRIPTION { get; set; }


    
        [JsonProperty("ApplicantExpLimit")]
        public int APPLICANT_EXPOSURE_LIMIT { get; set; }


     
        [JsonProperty("Multiplier")]
        public int MULTIPLIER { get; set; }


       
        [JsonProperty("GroupExposureLimit")]
        public int GROUP_EXPOSURE_LIMIT { get; set; }




     
    
        [JsonProperty("GroupID")]
        public int GROUP_ID { get; set; }


    
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }     
    }
}
