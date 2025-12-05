using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class DisbursementDataResponse : BaseResponse
    {
        public List<DisbursementDataProperties> disbursementList;        
    }
    public class DisbursementReportResponse : BaseResponse
    {
        public List<DisbursementReportProperties> disbreportList;
    }
}
