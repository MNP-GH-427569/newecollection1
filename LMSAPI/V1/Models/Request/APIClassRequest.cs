using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;

namespace LMSAPI.V1.Models.Request
{
    public class APIClassRequest
    {

        public List<APIClassRequestDetails> ASSET_BRANCH_DETAILS { get; set; }

    }
    public class APIClassRequestDetails
    {
        [JsonProperty("FieldName")]
        public string FIELD_NAME { get; set; }

        [JsonProperty("FieldType")]
        public string FIELD_TYPE { get; set; }
    }
}
