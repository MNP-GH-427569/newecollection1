using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Properties
{
    public class ExceluploadProperties
    {
        public string loan_no { get; set; }

        public string cust_name { get; set; }
        // public string subcode { get; set; }
        public string product_name { get; set; }
        //[RegularExpression("^[0-9]+$", ErrorMessage = Invalid.Customer)]
        public string branch_name { get; set; }
        public string state { get; set; }
        public string excel_id { get; set; }
        public string exception_remarks { get; set; }
        public string status_id { get; set; }
        public string ALLOCATED_EMPCODE { get; set; }
        public string ALLOCATED_EMPNAME { get; set; }
    }
}
