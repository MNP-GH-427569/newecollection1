using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class IdentityTypeProperties
    {
   
      
        [JsonProperty("IdentityType")]
        public string IDENTITY_TYPE { get; set; }

       
        [JsonProperty("Validity")]
        public int VALIDITY { get; set; }

     
        [JsonProperty("Maxlength")]
        public int MAXLENGTH { get; set; }

        
        [JsonProperty("DataType")]
        public int DATA_TYPE { get; set; }


      
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }


        [JsonProperty("IdentityTypeID")]
        public int IDENTITY_TYPE_ID { get; set; }

      

    }
    public class IdentityTypeDetailProperties
    {
       
        [JsonProperty("UsedFor")]
        public int USED_FOR { get; set; }

    }
}
