using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;

namespace LMSAPI.V1.Models.Response
{
    public class PDCUpdationResponse : BaseResponse
    {
        public string outputMessage { get; set; }
        public List<PDCUpdationProperties> instList;

        public List<PDCDataProperties> pdcDataList { get; set; }
        public List<PDCDataApplicationProperties> pdcApplicationList { get; set; }
    }
}
