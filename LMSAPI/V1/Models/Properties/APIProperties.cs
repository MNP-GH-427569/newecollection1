using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPI.V1.Models.Properties
{
    public class APIProperties
    {
        [JsonProperty("APIName")]
        public string API_NAME { get; set; }
        [JsonProperty("TableName")]
        public string TABLE_NAME { get; set; }
        [JsonProperty("HisTableName")]
        public string HIS_TABLE_NAME { get; set; }
        [JsonProperty("TableID")]
        public int TABLE_ID { get; set; }
    }
    public class APIListDtlProperties
    {
        [JsonProperty("ParameterID")]
        public string PARAMETER_ID { get; set; }
        [JsonProperty("ParameterName")]
        public string PARAMETER_NAME { get; set; }
        [JsonProperty("ParameterType")]
        public int PARAMETER_TYPE { get; set; }
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("KeyID")]
        public int KEY_ID { get; set; }
        [JsonProperty("TableID")]
        public int TABLE_ID { get; set; }
        [JsonProperty("IsFK")]
        public int IS_FK { get; set; }
        [JsonProperty("ParameterDataType")]
        public string PARAMETER_DATA_TYPE { get; set; }
        [JsonProperty("IsCompoundKey")]
        public int IS_COMPOUND_KEY { get; set; }
        [JsonProperty("CompoundKeyLength")]
        public int COMPOUND_KEY_LENGTH { get; set; }
    }
    public class APIDataProperties
    {
        [JsonProperty("ParameterValue")]
        public string PARAMETER_VALUE { get; set; }
    }

    public class APIProcedureProperties
    {
        [JsonProperty("ProcedureName")]
        public string PROCEDURE_NAME { get; set; }
        [JsonProperty("ProcedureID")]
        public int PROCEDURE_ID { get; set; }      
    }
    public class APIFunctionProperties
    {
        [JsonProperty("FunctionName")]
        public string FUNCTION_NAME { get; set; }
        [JsonProperty("FunctionID")]
        public int FUNCTION_ID { get; set; }
    }
    public class ReportFieldProperties
    {
        [JsonProperty("FieldName")]
        public string FIELDNAME { get; set; }
        [JsonProperty("MappingName")]
        public string MAPPING_NAME { get; set; }
    }
    public class ReportProperties
    {
        [JsonProperty("ReportName")]
        public string REPORT_NAME { get; set; }
        [JsonProperty("ReportID")]
        public int REPORT_ID { get; set; }
    }
    public class GetReportsProperties
    {
        public string resultset { get; set; }
    }
}
