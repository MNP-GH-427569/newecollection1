using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPI.V1.Models.Properties

{
    public class UserMasterProperties
    {


        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }

        [JsonProperty("UserName")]
        public string USER_NAME { get; set; }


        [JsonProperty("UserAbbr")]
        public string USER_ABBREVIATION { get; set; }


        [JsonProperty("Password")]
        public string PASSWORD { get; set; }


        [JsonProperty("EmpName")]
        public string EMP_NAME { get; set; }


        [JsonProperty("EmpCode")]
        public string EMP_CODE { get; set; }

        [JsonProperty("ContactNo")]
        public string CONTACTNO { get; set; }

        [JsonProperty("EmailID")]
        public string EMAILID { get; set; }


        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }


        [JsonProperty("UserID")]
        public int USER_ID { get; set; }

        [JsonProperty("CategoryID")]
        public int CATEGORY_ID { get; set; }

        [JsonProperty("SubCategory")]
        public int SUB_CATEGORY { get; set; }

    }
    public class UserRoleProperties
    {
        [JsonProperty("RoleID")]
        public int ROLE_ID { get; set; }

        [JsonProperty("RoleName")]
        public string ROLE_NAME { get; set; }
    }
    public class UserProperties
    {
        [JsonProperty("UserName")]
        public string USER_NAME { get; set; }
    }
}
