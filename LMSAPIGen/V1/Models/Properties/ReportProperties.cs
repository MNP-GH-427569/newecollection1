using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class ReportProperties
    {
    }
    public class GetReportProperties
    {

        public int FUNCTION_ID { get; set; }
        public string FUNCTION_NAME { get; set; }
        public string ROUTER_LINK { get; set; }
        public string HREF { get; set; }
        public string HAS_SUB_MENU { get; set; }
        public int PARENT_ID { get; set; }
        public string ICON { get; set; }
        public int REPORT_ID { get; set; }
        public string REPORT_NAME { get; set; }
        public string REPORT_PARM1 { get; set; }
        public string REPORT_PARM2 { get; set; }
        public string REPORT_PARM22 { get; set; }
        public string REPORT_PARM3 { get; set; }
        public string REPORT_PARM41 { get; set; }
        public string REPORT_PARM42 { get; set; }
        public string REPORT_PARM5 { get; set; }
        public int STATUS { get; set; }
        public string UPDATED_DATE { get; set; }
    }
}
