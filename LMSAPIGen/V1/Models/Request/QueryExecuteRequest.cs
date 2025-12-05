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
    public class QueryExecuteRequest
    {
       

        [Required(ErrorMessage = "Query is required")]    
        [JsonProperty("Query")]
        public string QUERY { get; set; }


    }
}
