using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class CustomerResponse
    {
        public List<CustomerVerifyProperties> CustomerList { get; set; }
    }
}
