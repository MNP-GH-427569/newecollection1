using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties

{
    public class ManufacturerProperties
    {
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("ManufacturerID")]
        public int MANUFACTURER_ID { get; set; }
        [JsonProperty("ManufacturerCode")]
        public string MANUFACTURER_CODE { get; set; }
        [JsonProperty("ManufacturerName")]
        public string MANUFACTURER_NAME { get; set; }
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }       

    }
}
