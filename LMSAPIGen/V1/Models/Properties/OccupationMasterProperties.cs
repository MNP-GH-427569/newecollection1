using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class OccupationMasterProperties
    {
     
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [JsonProperty("Occupation")]
        public string OCCUPATION { get; set; }


        [JsonProperty("ProfileType")]
        public int PROFILE_TYPE { get; set; }

      
        [JsonProperty("IsCautionProfile")]
        public int IS_CAUTION_PROFILE { get; set; }


       
        [JsonProperty("MinAge")]
        public int MIN_AGE { get; set; }

  
        [JsonProperty("MaxAge")]
        public int MAX_AGE { get; set; }

      
        [JsonProperty("ExpYears")]
        public int EXP_YEARS { get; set; }


        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }



        [JsonProperty("OccupationID")]
        public int OCCUPATION_ID { get; set; }

    }
}
