using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class ReportDetailsProperties
    {
        [JsonProperty("REPORTID")]
        public int REPORT_ID { get; set; }
        [JsonProperty("REPORTNAME")]
        public string REPORT_NAME { get; set; }
        [JsonProperty("REPORTPARM1")]
        public string REPORT_PARM1 { get; set; }
        [JsonProperty("REPORTPARM2")]
        public string REPORT_PARM2 { get; set; }
        [JsonProperty("REPORTPARM22")]
        public string REPORT_PARM22 { get; set; }
        [JsonProperty("REPORTPARM3")]
        public string REPORT_PARM3 { get; set; }
        [JsonProperty("REPORTPARM41")]
        public string REPORT_PARM41 { get; set; }
        [JsonProperty("REPORTPARM42")]
        public string REPORT_PARM42 { get; set; }
        [JsonProperty("REPORTPARM5")]
        public string REPORT_PARM5 { get; set; }
        [JsonProperty("STATUS")]
        public int STATUS { get; set; }
        [JsonProperty("UPDATEDDATE")]
        public string UPDATED_DATE { get; set; }
    }
}
