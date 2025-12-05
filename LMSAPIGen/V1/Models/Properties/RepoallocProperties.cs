using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class RepoallocProperties
    {
        public string LOAN_NO { get; set; }
        public string STATE { get; set; }
        public string BRANCH { get; set; }
        public string ALLOCATED_EMP_CODE { get; set; }
        public string ALLOCATED_EMP_NAME { get; set; }
        public string REQUESTED_BY { get; set; }
        public string REQUESTED_DATE { get; set; }
        public int allocation_id { get; set; }
    }
    public class ReportgetProperties
    {
        public string LOAN_NO { get; set; }
        public string STATE { get; set; }
        public string BRANCH { get; set; }
        public string ALLOCATED_EMP_CODE { get; set; }
        public string ALLOCATED_EMP_NAME { get; set; }
        public string REQUESTED_BY { get; set; }
        public string REQUESTED_DATE { get; set; }
        public int allocation_id { get; set; }
        public string customer_name { get; set; }
        public string calling_feedback { get; set; }
        public string home_visit_remark { get; set; }
        public byte[] visit { get; set; }
        public string allocated_emp_code { get; set; }
        public string allocated_emp_name { get; set; }
        public string allocated_date { get; set; }
    }

    public class productlistProperties
    {
        public string product_id { get; set; }
        public string product_name { get; set; }

    }
}
