using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class RepoAllocationResponse : BaseResponse
    {
        public string Message { get; set; }
        public List<RepoAllocationProperties> RepoList;

        //public List<RepoloanProperties> LoanList;

    }
    public class RepoEmpResponse : BaseResponse
    {
        //public string user_id { get; set; }
        public string staff_name { get; set; }
        public string message { get; set; }
    }
    public class RepoResponse : BaseResponse
    {
        public string message { get; set; }
        public List<RepoallocProperties> repoProperties { get; set; }

    }
    public class RepoApproveResponse : BaseResponse
    {
        public string message { get; set; }
    }

    public class ReallocateResponse : BaseResponse
    {
        public string message { get; set; }
    }
    public class ReportgetResponse : BaseResponse
    {

        public List<ReportgetProperties> reportProperties { get; set; }

    }
    public class productlistResponse : BaseResponse
    {

        public List<productlistProperties> productProperties { get; set; }

    }
}
