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
    public class DocumentChkDtlsRequest
    {
        [Required(ErrorMessage = "Document is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid document id")]      
        [JsonProperty("DocumentID")]
        public int DOCUMENT_ID { get; set; }

        [Required(ErrorMessage = "Days is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid days")]       
        [JsonProperty("Days")]
        public int DAYS { get; set; }
       
    }
}
