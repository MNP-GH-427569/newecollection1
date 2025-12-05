using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Response
{
    public class CibilSmsResponse : BaseResponse
    {
        public List<CibilSms5Properties> lst5 { get; set; }
        public List<CibilSmsProperties1> lst1 { get; set; }
       // public List<MobileProperties> mobilelist { get; set; }


    }

    public class LoanCountResponse : BaseResponse
    {
        public List<CibilSmsProperties2> lst2 { get; set; }

        public List<LoanCountProperties> LoanCountList { get; set; }

    }


    public class SearchResponse : BaseResponse
    {
        public List<CibilSmsProperties> lst { get; set; }

    }

    public class DashboardResponse : BaseResponse
    {
        public List<DashboardProperties> dashlist { get; set; }

    }

    public class DashboardReportssResponse : BaseResponse
    {
        public List<DashboardReportssProperties> dashreportlist { get; set; }

    }

    public class ReportssResponse : BaseResponse
    {
        public List<ReportssProperties> reportlist { get; set; }

    }

    public class InsertResponse : BaseResponse
    {
        public List<InsertProperties> insertlist { get; set; }

    }

}
