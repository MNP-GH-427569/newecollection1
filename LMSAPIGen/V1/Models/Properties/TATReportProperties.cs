using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class TATReportProperties
    {
        [JsonProperty("ApplicationID")]
        public string APPLICATION_ID { get; set; }
        [JsonProperty("FunctionName")]
        public string FUNCTION_NAME { get; set; }
        [JsonProperty("WorkStartTime")]
        public string WORK_START_TIME { get; set; }      
        [JsonProperty("AssignedTime")]
        public string ASSIGNED_TIME { get; set; }
        [JsonProperty("EndTime")]
        public string END_TIME { get; set; }
        [JsonProperty("EmpCode")]
        public string Empcode { get; set; }
    }
}
