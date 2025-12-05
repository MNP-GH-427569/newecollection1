using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPI.V1.Models.Properties
{
    public class AdhocProperties
    {
    }
    public class AdhocChargeProperties
    {
        [JsonProperty("ChargeId")]
        public int CHARGE_ID { get; set; }
        [JsonProperty("ChargeCode")]
        public string CHARGE_CODE { get; set; }
        [JsonProperty("ChargeDesc")]
        public string CHARGE_DESCRIPTION { get; set; }
    }

    public class GetProperties
    {
        [JsonProperty("loanid")]
        public string loanid { get; set; }
        [JsonProperty("userid")]
        public string userid { get; set; }
        //[JsonProperty("inputdata")]
        //public string inputdata { get; set; }
        [JsonProperty("enterby")]
        public string enterby { get; set; }
        [JsonProperty("enterby_remarks")]
        public string enterby_remarks { get; set; }
        [JsonProperty("entered_date")]
        public string entered_date { get; set; }

        [JsonProperty("attachment")]
        public byte[] attachment { get; set; }
        [JsonProperty("attachment_extention")]
        public string attachment_extention { get; set; }
        [JsonProperty("request_id")]
        public string request_id { get; set; }
        [JsonProperty("inputcnt")]
        public string inputcnt { get; set; }
    }

    public class ViewerProperties
    {
        [JsonProperty("loanid")]
        public string loanid { get; set; }
        [JsonProperty("inputdata")]
        public string inputdata { get; set; }
        [JsonProperty("userid")]
        public string userid { get; set; }
        [JsonProperty("enterby")]
        public string enterby { get; set; }
        [JsonProperty("enterby_remarks")]
        public string enterby_remarks { get; set; }
        [JsonProperty("entered_date")]
        public string entered_date { get; set; }
        [JsonProperty("approved_by")]
        public string approved_by { get; set; }
        [JsonProperty("approved_date")]
        public string approved_date { get; set; }
        [JsonProperty("approved_remarks")]
        public string approved_remarks { get; set; }

        [JsonProperty("attachment")]
        public byte[] attachment { get; set; }
        [JsonProperty("attachment_extention")]
        public string attachment_extention { get; set; }

    }
    public class legalchargeProperties
    {
        [JsonProperty("charge_id")]
        public string charge_id { get; set; }
        [JsonProperty("charge_description")]
        public string charge_description { get; set; }

    }
    public class GetChargeDtlsProperties
    {
        [JsonProperty("ChargeId")]
        public int CHARGE_ID { get; set; }
        [JsonProperty("ChargeCode")]
        public string CHARGE_CODE { get; set; }
        [JsonProperty("ChargeDesc")]
        public string CHARGE_DESCRIPTION { get; set; }
    }
}
