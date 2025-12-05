using APIBaseClassLibrary.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Response
{
    public class GSTCalcResponse :BaseResponse
    {

        public decimal TaxableAmount { get; set; }
        public decimal GSTAmount { get; set; }
        public decimal CessAmount { get; set; }
    }
}
