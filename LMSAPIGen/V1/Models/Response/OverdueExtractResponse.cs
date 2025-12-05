using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
namespace LMSAPIGen.V1.Models.Response
{
    public class OverdueExtractResponse : BaseResponse
    {
        public List<OverdueExtractProperties> overdueList;       
    }
    public class OverdueReportResponse : BaseResponse
    {
        public List<LoanOverdueProperties> lnoverdueList;
    }
}
