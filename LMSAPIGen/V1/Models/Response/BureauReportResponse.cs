using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPIGen.V1.Models.Properties;
using APIBaseClassLibrary.V1.Models.Response;

namespace LMSAPIGen.V1.Models.Response
{
    public class BureauReportResponse  :BaseResponse
    {
        public List<BureauReportProperties> BureauReportList;
    }
}
