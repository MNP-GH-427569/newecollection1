using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class EmployerMasterResponse:BaseResponse
    {
        public List<EmployerMasterProperties> employerList { get; set; }
        public List<IndustryProperties> industryList { get; set; }
        public List<SubIndustryProperties> subindustryList { get; set; }
        public List<CommonMasterProperties> statusList { get; set; }
        public List<CommonMasterProperties> businessNatureList { get; set; }
        public List<CommonMasterProperties> sectorList { get; set; }
        public List<CommonMasterProperties> superGroupList { get; set; }
        public List<CommonMasterProperties> companyTypeList { get; set; }
        public List<CommonMasterProperties> employerCategoryList { get; set; }
    }
}
