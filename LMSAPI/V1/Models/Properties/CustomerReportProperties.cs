using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPI.V1.Models.Properties
{
    public class CustomerReportProperties
    {
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }

        [JsonProperty("FirstName")]
        public string FirstName { get; set; }

        [JsonProperty("LastName")]
        public string LastName { get; set; }

        [JsonProperty("Gender")]
        public string Gender { get; set; }

        [JsonProperty("DOB")]
        public string DOB { get; set; }

        [JsonProperty("Mobile")]
        public string Mobile { get; set; }

        [JsonProperty("VerifiedBy")]
        public string VerifiedBy { get; set; }

        [JsonProperty("Status")]
        public string Status { get; set; }
        
        [JsonProperty("Application_ID")]
        public string Application_ID { get; set; }

    }
}
