using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class APIResponse:BaseResponse
    {
        public List<APIDataProperties> apiDataList { get; set; }
        public List<APIFnTableProperties> apiFnTableList { get; set; }
        public string outputMessage { get; set; }

       // public List<LMSAPIGen.V1.BLL.HashTableClass> hashTableClasses { get; set; }
    }
}
