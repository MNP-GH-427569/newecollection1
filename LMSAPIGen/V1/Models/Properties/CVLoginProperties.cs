using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    
    public class CVUserRoles
    {
        public string roleId { get; set; }
    }
    public enum CVLoginStatus
    {
        validUser = 1,
        inValidUser = 0

    }
    public class CVLoginBranchProperties
    {
        public decimal branch_id { get; set; }

        public string branch_name { get; set; }
    }
    public class CVRoleFunctionProperties
    {
        [JsonProperty("FunctionID")]
        public string FunctionId { get; set; }
        [JsonProperty("FunctionName")]
        public string FunctionName { get; set; }
        [JsonProperty("RouterLink")]
        public string RouterLink { get; set; }
        [JsonProperty("Href")]
        public string Href { get; set; }
        [JsonProperty("HasSubMenu")]
        public string HasSubMenu { get; set; }
        [JsonProperty("ParentID")]
        public string ParentID { get; set; }
        [JsonProperty("Icon")]
        public string Icon { get; set; }
    }
}
