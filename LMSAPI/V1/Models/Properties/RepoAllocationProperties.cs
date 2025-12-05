using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Properties
{
    public class RepoAllocationProperties
    {
        public string State { get; set; }
        public string Branch_name { get; set; }
        public string Loan_No { get; set; }
        public string Cust_Name { get; set; }
        public decimal FC_Amount { get; set; }
        public string Closed_Date { get; set; }
        public string allocated_empname { get; set; }
        public string allocated_empcode { get; set; }









    }
    public class RepoloanProperties
    {
        public string loan_no { get; set; }
    }
}
