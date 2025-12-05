using System;
using System.Collections.Generic;
using System.Linq;
using LMSAPI.V1.Models.Properties;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;

namespace LMSAPI.V1.Models.Response
{
    public class AutoSMSdeliveredResponce : BaseResponse
    {
        public string Message { get; set; }
      public List<AutoSMSdeliveredProperties> lst;
        
    }
}
