using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
namespace LMSAPI.V1.Models.Response
{
    public class DSAResponse : BaseResponse
    {
        public List<DSADSEProperties> dSADSEPList { get; set; }
        public List<AccountSearchProperties> accountNoList { get; set; }
        public List<CountryProperties> countryList { get; set; }
        public List<CommonMasterProperties> statusList { get; set; }
        public List<BankMasterProperties> bankList { get; set; }
        public List<CommonMasterProperties> gstTypeList { get; set; }
        public List<CommonMasterProperties> accTypeList { get; set; }      
      //  public List<DsaIdentityProperties> dsaIdentityList { get; set; }
    }
    public class DSABranchResponse: BaseResponse
    {
        public List<DsaBranchProperties> dsaBranchList { get; set; }        
    }
    public class DSAAgentResponse : BaseResponse
    {
        public List<DsaAgentProperties> dsaAgentList { get; set; }
        //public int agentId { get; set; }
        //public string agent { get; set; }
    }
}
