using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;

namespace LMSAPI.V1.Models.Response
{
    public class LoanDtlsResponse : BaseResponse
    {
          public List<LoanDtlsProperties> loandtlsList;
      
        //public List<LoandataProperties> loanDataList;
        //public List<LoandetailsProperties> loanDetailsList;

    }
    public class LoanDetailsResponse : BaseResponse
    {
        public List<LoandataProperties> loanDataList;
        public List<LoandetailsProperties> loanDetailsList;
        public List<ForeclosurePropoerties> foreclosures;
        public List<InterestCertificateProperties> certificateProperties;
    }
    public class CheckDealerResponse:BaseResponse
    {

    }
    
}
