using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class FormFieldRangeProperties
    {     
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [JsonProperty("FormId")]
        public int FORM_ID { get; set; }

        [JsonProperty("FieldID")]
        public int FIELD_ID { get; set; }

        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }

        [JsonProperty("FormName")]
        public string FORM_NAME { get; set; }

        [JsonProperty("FieldName")]
        public string FIELD_NAME { get; set; }

        [JsonProperty("FormFieldRangeId")]
        public int FORM_FIELD_RANGE_ID { get; set; }   
    }
    public class RangeDetailsProperties
    {
        [JsonProperty("FormFieldRangeID")]
        public int FORM_FIELD_RANGE_ID { get; set; }

        [JsonProperty("RangeFrom")]
        public decimal RANGE_FROM { get; set; }

        [JsonProperty("RangeTo")]
        public decimal RANGE_TO { get; set; }

        [JsonProperty("RangeFromTo")]
        public string RANGE_FROM_TO { get; set; }
    }
    public class FormProperties
    {
        [JsonProperty("FormId")]
        public int FORM_ID { get; set; }

        [JsonProperty("FormName")]
        public string FORM_NAME { get; set; }
    }
    public class FieldProperties
    {
        [JsonProperty("FieldId")]
        public int FIELD_ID { get; set; }

        [JsonProperty("FieldName")]
        public string FIELD_NAME { get; set; }
    }
}
