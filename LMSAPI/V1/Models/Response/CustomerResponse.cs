using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using LMSAPI.V1.Models.Properties;
using APIBaseClassLibrary.V1.Models.Response;

namespace LMSAPI.V1.Models.Response
{
    public class CustomerResponse : BaseResponse
    {
        public List<CustomerVerifyProperties> CustomerList { get; set; }
    }
}
