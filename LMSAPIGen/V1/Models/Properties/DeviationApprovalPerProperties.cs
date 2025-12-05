using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties

{

    public class DeviationApprovalPerProperties
    {

        [JsonProperty("DevApprPerID")]
        public int DEV_APPR_PER_ID { get; set; }

        [JsonProperty("PolicyID")]
        public int POLICY_ID { get; set; }

        [JsonProperty("ApprovalLevel")]
        public string APPROVAL_LEVEL { get; set; }


        [JsonProperty("PolicyName")]
        public string POLICY_NAME { get; set; }

    }
    public class DeviationApprovalDtlProperties
    {


       
        [JsonProperty("PolicyID")]
        public int POLICY_ID { get; set; }

        [JsonProperty("ApprovalLevel")]
        public string APPROVAL_LEVEL { get; set; }

     
        [JsonProperty("RoleID")]
        public int ROLE_ID { get; set; }

       
         [JsonProperty("RoleName")]
        public string ROLE_NAME { get; set; }

        [JsonProperty("EmpCode")]
        public string EMP_CODE { get; set; }

    }
    
}
