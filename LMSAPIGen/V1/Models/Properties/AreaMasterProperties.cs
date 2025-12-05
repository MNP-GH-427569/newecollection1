using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class AreaMasterProperties
    {
        
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

      
        [JsonProperty("AreaName")]
        public string AREA_NAME { get; set; }



        
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

       
        [JsonProperty("AreaID")]
        public int AREA_ID { get; set; }



        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }
     
    }
    public class AreaDetailProperties
    {
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("BranchName")]
        public string BRANCH_NAME { get; set; }
      
    }
}
