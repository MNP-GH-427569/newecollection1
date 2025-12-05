using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;


namespace LMSAPI.V1.Models.Properties
{
    public class HR_RegistrationProperties
    {      
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [JsonProperty("EmpCode")]
        public string EMP_CODE { get; set; }
      
        [JsonProperty("IMEINo")]
        public string IMEI_NO { get; set; }

        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
    }
}
