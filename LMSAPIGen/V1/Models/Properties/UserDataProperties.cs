using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties

{
    public class UserDataProperties
    {

         
        [JsonProperty("EmpCode")]
        public string EMP_CODE { get; set; }

        [JsonProperty("UserType")]
        public int USER_TYPE { get; set; }
        [JsonProperty("EmpName")]
        public string EMP_NAME { get; set; }


    }

}
