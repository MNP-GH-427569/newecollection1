using APIBaseClassLibrary.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class PreviousDataResponse : BaseResponse
    {
        public List<ApplicationProperties> List { get; set; }
    }
    public class ApplicationProperties
    {
        public string application_id { get; set; }
    }
}
