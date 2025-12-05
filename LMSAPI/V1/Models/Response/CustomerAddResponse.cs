using APIBaseClassLibrary.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Response
{
    public class CustomerAddResponse : BaseResponse
    {
        public string CustomerId { get; set; }
    }

    public class AddressEntryResponse : BaseResponse
    {
        public string CustomerId { get; set; }
    }

    public class IdentityEntryResponse : BaseResponse
    {
        public string CustomerId { get; set; }
    }
}
