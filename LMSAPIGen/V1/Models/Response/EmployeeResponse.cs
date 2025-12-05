using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Response
{
    public class EmployeeResponse : BaseResponse
    {
        [JsonProperty("EmpName")]
        public string empName { get; set; }
       
    }
}
