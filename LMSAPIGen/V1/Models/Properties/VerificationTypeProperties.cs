using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class VerificationTypeProperties
    {

        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("VerificationTypeID")]
        public int VERIFICATION_TYPE_ID { get; set; }
        [JsonProperty("VerificationType")]
        public string VERIFICATION_TYPE { get; set; }

        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }
    }
}
