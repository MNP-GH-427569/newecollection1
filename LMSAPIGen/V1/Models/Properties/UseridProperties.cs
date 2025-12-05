using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class UseridProperties
    {
        [JsonProperty("Emp_name")]
        public string emp_name { get; set; }
    }
}
