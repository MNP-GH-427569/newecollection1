using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Response
{
    public class CustomerDataResponse : BaseResponse
    {
        public List<CustDataProperties> CustomerDataList { get; set; }
        public List<CustomerAddress> CustomerAddressList { get; set; }
        public List<CustomerIdentity> CustomerIdentities { get; set; }

        public List<Customers> CustomersList { get; set; }
    }
}
