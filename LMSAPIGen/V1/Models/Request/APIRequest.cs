using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Request
{
    public class APIRequest
    {

        [JsonProperty("WhereData")]
        public string WHERE_DATA { get; set; }


     
        [JsonProperty("Data")]
        public string DATA { get; set; }

        //[JsonProperty("CompoundKeyData")]
        //public string COMPOUND_KEY_DATA { get; set; }

    }
}
