using APIBaseClassLibrary.V1.Models.Response;
using ECOLLECTION.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace ECOLLECTION.V1.Models.Response
{
    public class LoanIdResponse : BaseResponse
    {
        public string loan_id { get; set; }
    }
}
