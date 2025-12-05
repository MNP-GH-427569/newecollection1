using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;

namespace LMSAPI.V1.Models.Response
{
    public class ReportDetailsResponse:BaseResponse
    {
        public List<ReportDetailsProperties> reportDetailsList { get; set; }
    }
    public class GenerateReportResponse : BaseResponse
    {
        public List<GetReportsProperties> resulset { get; set; }
        public string header { get; set; }
        public string Urls { get; set; }
        public string Url_Params { get; set; }
        public string link_fields { get; set; }
        public int last_level { get; set; }
        public string ChartType { get; set; }
        public string x_param { get; set; }
        public string y_param { get; set; }
        public List<ReportChartProperties> chartdata { get; set; }

    }
}
