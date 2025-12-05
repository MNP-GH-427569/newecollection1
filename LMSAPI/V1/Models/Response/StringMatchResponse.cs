using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;

namespace LMSAPI.V1.Models.Response
{
    public class StringMatchResponse : BaseResponse
    {
        public int MatchPercentage { get; set; }
    }
}
