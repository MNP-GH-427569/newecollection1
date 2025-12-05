using APIBaseClassLibrary.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class RepoAgencyResponse : BaseResponse
    {
        public List<RepoProperties> AgencyList { get; set; }
    }
    public class RepoProperties
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
