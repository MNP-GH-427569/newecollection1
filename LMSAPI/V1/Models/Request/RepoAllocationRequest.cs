using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Request
{
    public class ReallocationRequest
    {
        public string ALLOCATED_EMP_CODE { get; set; }
        public string REALLOCATED_EMP_NAME { get; set; }
        public string REALLOCATED_EMP_CODE { get; set; }
        public string REALLOCATED_DATE { get; set; }
        public string LOAN_NO { get; set; }
        public int flag { get; set; }

    }
    public class ReportgetRequest
    {
        public string DATE { get; set; }

    }
    public class ApprovegetRequest
    {
        // public List<Repoallocation> Repo { get; set; }
        public int flag { get; set; }
        public string LOAN_NO { get; set; }
        public int allocation_id { get; set; }
    }
    public class RepoAllocationRequest
    {
        public int flag { get; set; }
        public string loan_no { get; set; }

    }
    public class Repo_empcode_Request
    {
        //public int flag { get; set; }
        public string emp_code { get; set; }
        //public string emp_name { get; set; }

    }
    public class RepoRequest
    {
        public List<Repoallocation> Repo { get; set; }
        public int flag { get; set; }
       public string LOAN_NO { get; set; }
    }
    public class Repoallocation
    {
        // public List<Repoallocation> Repo { get; set; }
        public string LOAN_NO { get; set; }
        public string STATE { get; set; }
        public string BRANCH { get; set; }
        public string ALLOCATED_EMP_CODE { get; set; }
        public string ALLOCATED_EMP_NAME { get; set; }
        public string REQUESTED_BY { get; set; }
        public string REQUESTED_DATE { get; set; }
        public int allocation_id { get; set; }
        // public int STATUS { get; set; }

    }

    public class RepoapproveRequest
    {
        public int allocation_id { get; set; }
        // public int STATUS { get; set; }
        public string APPROVED_BY { get; set; }
        public string APPROVED_DATE { get; set; }
        public string LOAN_NO { get; set; }
        public int flag { get; set; }
        public string remarks { get; set; }

    }
    public class AdduserRequest
    {
        public string emp_code { get; set; }
        public int prod_id { get; set; }
        public int flag { get; set; }

    }
    public class ReallocationgetRequest
    {
        // public List<Repoallocation> Repo { get; set; }
        public int flag { get; set; }
        public string LOAN_NO { get; set; }
        public string emp_code { get; set; }
    }
    public class productlistRequest
    {
        // public List<Repoallocation> Repo { get; set; }

    }
}
