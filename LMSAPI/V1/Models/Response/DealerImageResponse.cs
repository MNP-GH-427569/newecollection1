using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPI.V1.Models.Properties;
using APIBaseClassLibrary.V1.Models.Response;

namespace LMSAPI.V1.Models.Response
{
    public class DealerImageResponse :BaseResponse
    {
        public List<DealerImageProperties> ImageList { get; set; }
    }
}
