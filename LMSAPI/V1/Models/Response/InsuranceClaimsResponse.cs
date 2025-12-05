using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static LMSAPI.V1.Models.Properties.hospitalinsuranceproperties;

namespace LMSAPI.V1.Models.Response
{
    public class InsuranceClaimsResponse : BaseResponse
    {
        public List<ClaimsProperties> custname { get; set; }

        public List<sendbackdocproperties> sendbackinsurancedoc { get; set; }
        public List<sendbackhospproperties> sendbackhospildoc { get; set; }

        public List<InsuranceClaimsProperties>  droplist { get; set; }
    }


    public class InsuranceinsertResponce : BaseResponse
    {
        public string message { get; set; }
    }

    public class InsuranceDocumentUploadResponse :BaseResponse
    {
        
    }
    public class  ClaimCheckerFetchdataResponse :BaseResponse
    {

        public List<hospitalclaimdocumentproperties> hospdocs { get; set; }
        public List<insuranceclaimproperties> insurancedocs { get; set; }

       public List<insuranceclaimcheckerProperties> droplist { get; set; }

    }
    public class hospialClaimCheckerFetchdataResponse : BaseResponse
    {
       

        public List<insuranceclaimcheckerProperties> droplist { get; set; }

    }
    public class ClaimCheckerinsertResponse:BaseResponse
    {

    }

    public class hospitalclaimviewerResponse:BaseResponse
    {
        public List<hospitalclaimdocumentproperties> HospitalClaimview { get; set; }
        public List<insuranceclaimproperties> InsuranceClaimView { get; set; }
    }
}
