using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;

namespace LMSAPI.V1.Models.Response
{
    public class APIResponse:BaseResponse
    {
        public List<APIDataProperties> apiDataList { get; set; }
        public List<APIFnTableProperties> apiFnTableList { get; set; }
        public string outputMessage { get; set; }

        public List<LMSAPI.V1.BLL.HashTableClass> hashTableClasses { get; set; }
    }
    public class ReportDataResponse : BaseResponse
    {
        public List<ReportFieldProperties> reportFieldList { get; set; }
        public List<ReportProperties> reportList { get; set; }
    }
    //public class GenerateReportResponse : BaseResponse
    //{
    //    public List<GetReportsProperties> resulset { get; set; }
    //    public string header { get; set; }
    //}
}
