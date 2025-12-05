using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Request
{
    public class ExceluploadRequest
    {
        //public int flag { get; set; }

        public string userId { get; set; }

        public string excelName { get; set; }

        public List<Excelupload> excel { get; set; }
    }
    public class Excelupload
    {

        public string loan_no { get; set; }

        public string cust_name { get; set; }
        // public string subcode { get; set; }
        public string product_name { get; set; }
        //[RegularExpression("^[0-9]+$", ErrorMessage = Invalid.Customer)]
        public string branch_name { get; set; }
        public string state { get; set; }
        //  [RegularExpression(@"^[C|D]{1}$", ErrorMessage ="Invalid Transaction Type")]
        public string ALLOCATED_EMPNAME { get; set; }
        public string ALLOCATED_EMPCODE { get; set; }


    }
}
