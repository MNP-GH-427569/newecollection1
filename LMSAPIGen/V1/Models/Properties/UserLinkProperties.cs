using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties

{

    public class UserLinkProperties
    {

        [JsonProperty("UserLinkID")]
        public int USER_LINK_ID { get; set; }

        [JsonProperty("LinkName")]
        public string LINK_NAME { get; set; }

    }
    public class UserLinkTemplateProperties
    {

        [JsonProperty("FIELD_ID")]
        public int FIELD_ID { get; set; }

        [JsonProperty("TemplateField")]
        public string TEMPLATE_FIELD { get; set; }

        [JsonProperty("FieldName")]
        public string FIELD_NAME { get; set; }

    }
    public class UserLinkDtlProperties
    {


       
        [JsonProperty("Template")]
        public string TEMPLATE { get; set; }

       
        [JsonProperty("RoleID")]
        public int ROLE_ID { get; set; }

        [JsonProperty("NotificationSender")]
        public int NOTIFICATION_SENDER { get; set; }

        [JsonProperty("RoleName")]
        public string ROLE_NAME { get; set; }

        [JsonProperty("EmpCode")]
        public string EMP_CODE { get; set; }

       
        [JsonProperty("UserType")]
        public int USER_TYPE { get; set; }
    }
    public class UserBranchLinkRequestProperties
    {
        [JsonProperty("FirmId")]
        public int FIRM_ID { get; set; }


        [JsonProperty("REQUEST_ID")]
        public int USER_BRANCH_LINK_ID { get; set; }

        [JsonProperty("USER_ID")]
        public string USER_ID { get; set; }

        [JsonProperty("BRANCH_ID")]
        public int BRANCH_ID { get; set; }

        [JsonProperty("BRANCH_NAME")]
        public string BRANCH_NAME { get; set; }


        [JsonProperty("STATUS_ID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("PRODUCT_ID")]
        public int PRODUCT_ID { get; set; }
        [JsonProperty("END_DATE")]
        public DateTime END_DATE { get; set; }
        [JsonProperty("REQUEST")]
        public string REQUEST { get; set; }
    }

}
