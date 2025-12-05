using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties

{
    public class UserSMSEmailProperties
    {

   
        [JsonProperty("ToFunctionId")]
        public int TO_FUNCTION_ID { get; set; }

        [JsonProperty("RoleID")]
        public int ROLE_ID { get; set; }

        [JsonProperty("UserID")]
        public int USER_ID { get; set; }

        [JsonProperty("ContactNo")]
        public string CONTACTNO { get; set; }

       
        [JsonProperty("EmailID")]
        public string EMAILID { get; set; }
   
    }    
}
