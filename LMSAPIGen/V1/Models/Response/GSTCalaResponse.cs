using APIBaseClassLibrary.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class GSTCalaResponse : BaseResponse
    {
        public decimal TaxableAmount { get; set; }
        public decimal GSTAmount { get; set; }
        public decimal CessAmount { get; set; }
    }
}
