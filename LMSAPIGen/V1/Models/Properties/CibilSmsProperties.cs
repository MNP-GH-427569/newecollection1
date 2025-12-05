using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class CibilSmsProperties
    {
        public string loan_id { get; set; }
        public string cust_id { get; set; }
        public string consumer_name { get; set; }
        public string mobile { get; set; }


    }

    public class CibilSmsProperties1

    {
        public string loan_id { get; set; }
        public string cust_id { get; set; }
        public string consumer_name { get; set; }
        public string mobile { get; set; }
        public string enter_by { get; set; }
        public string enter_date { get; set; }
        public string submission_date { get; set; }

    }
    public class CibilSmsProperties2
    {
        public string dpd { get; set; }

    }

    public class CibilSms5Properties
    {
        public string no_of_days_past_due { get; set; }

    }


    public class LoanCountProperties
    {
        public string loan_id { get; set; }
    }


    public class DashboardProperties
    {
        public string loan_id { get; set; }
        public string customer_id { get; set; }
        public string customer_name { get; set; }
        public string product_name { get; set; }
        public string mobile_no { get; set; }
        public string sent_date { get; set; }
        public string status { get; set; }
        public string exception { get; set; }

    }

    public class DashboardReportssProperties
    {
        public string loan_id { get; set; }

    }

    public class ReportssProperties
    {
        public string enter_by { get; set; }
        public string enter_date { get; set; }
        public string enter_name { get; set; }
        public string month { get; set; }

    }

    public class InsertProperties
    {
        public string loan_id { get; set; }
        public string cust_id { get; set; }
        public string consumer_name { get; set; }
        public string mobile { get; set; }
        public string enter_by { get; set; }
        public string enter_date { get; set; }
        public string submission_date { get; set; }

    }
    public class InsertsProperties
    {
        public string loan_id { get; set; }
        public string cust_id { get; set; }
        public string consumer_name { get; set; }
        public string mobile { get; set; }
    }
}
