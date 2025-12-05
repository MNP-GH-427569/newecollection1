using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties

{

    public class UserFieldLinkProperties
    {

        [JsonProperty("UserFieldLinkID")]
        public int USER_FIELD_LINK_ID { get; set; }

        [JsonProperty("LinkName")]
        public string LINK_NAME { get; set; }

    }
    public class UserFieldLinkDtlProperties
    {


       
        [JsonProperty("FormFieldID")]
        public int FORM_FIELD_ID { get; set; }

        [JsonProperty("FormFieldRangeID")]
        public int FORM_FIELD_RANGE_ID { get; set; }

        [JsonProperty("ToFunctionID")]
        public int TO_FUNCTION_ID { get; set; }

        [JsonProperty("RoleID")]
        public int ROLE_ID { get; set; }

       
         [JsonProperty("RoleName")]
        public string ROLE_NAME { get; set; }

        [JsonProperty("EmpCode")]
        public string EMP_CODE { get; set; }

       
        [JsonProperty("UserType")]
        public int USER_TYPE { get; set; }
    }
    
}
