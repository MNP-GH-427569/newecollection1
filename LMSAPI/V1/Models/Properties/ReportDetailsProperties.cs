using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPI.V1.Models.Properties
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
    public class ReportChartProperties
    {
        public int REPORT_ID { get; set; }
        public string chart_type { get; set; }
        public string head { get; set; }
        public string xaxis_param { get; set; }
        public string FIELD1 { get; set; }
        public string FIELD2 { get; set; }
        public string FIELD3 { get; set; }
        public string FIELD4 { get; set; }
        public string FIELD5 { get; set; }
    }
    public class ReportParamsProperties
    {
        public string report_parm1 { get; set; }
        public string report_parm2 { get; set; }
        public string report_parm22 { get; set; }
        public string report_parm3 { get; set; }
        public string report_parm41 { get; set; }
        public string report_parm42 { get; set; }
        public string report_parm5 { get; set; }
        public string chart_type { get; set; }

    }
    public class ReportPropertyNames
    {
        public string Header { get; set; }
        public string PropertyName { get; set; }
        public string PropertyType { get; set; }

    }
    public class QueryProperties
    {
        public string query { get; set; }
        public string header { get; set; }
        public string url { get; set; }
        public string Url_Params { get; set; }
        public string link_fields { get; set; }
        public string x_param { get; set; }
        public string y_param { get; set; }
        // public string parameters { get; set; }
    }
}
