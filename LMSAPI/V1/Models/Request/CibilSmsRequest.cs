using LMSAPI.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Request
{
    public class CibilSmsRequest
    {
        


    }


    public class LoanCountRequest
    {
    }

    public class SearchRequest
    {
    }


    public class DashboardRequest
    {


    }

    public class DashboardReportRequest
    {

        public string from_date { get; set; }
        public string to_date { get; set; }
        //public string enter_by { get; set; }

        public int flag { get; set; }
    }

    public class ReportRequest
    {
        //public string tomonth { get; set; }
        //public string frommonth { get; set; }

    }

    public class InsertRequest
    {
        //public string loan_id { get; set; }
        //public string cust_id { get; set; }
        //public string consumer_name { get; set; }
        //public string mobile { get; set; }
        public string submission_date { get; set; }
        public string enter_by { get; set; }
       // public string enter_date { get; set; }

        //  public List<InsertsProperties> insertslist { get; set; }


    }
}
