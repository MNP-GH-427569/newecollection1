using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;

namespace LMSAPI.V1.Models.Response
{
    public class InstScheduleResponse : BaseResponse
    {

        public List<InstScheduleProperties> instScheduleList { get; set; }       
        public int MaxAmount { get; set; }
    }
}
