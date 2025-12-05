using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static LMSAPIGen.V1.Models.Properties.hospitalinsuranceproperties;

namespace LMSAPIGen.V1.Models.Response
{
    public class InsuranceClaimsResponse : BaseResponse
    {

        public string customer_name { get; set; }
        public string SEND_BACK_REMARKS { get; set; }

        public List<InsuranceClaimsProperties> droplist { get; set; }
    }
    public class InsuranceinsertResponce : BaseResponse
    {
        public string message { get; set; }


    }
    public class InsuranceDocumentUploadResponse : BaseResponse
    {

    }
    public class ClaimCheckerFetchdataResponse : BaseResponse
    {

        public List<hospitalclaimdocumentproperties> hospdocs { get; set; }
        public List<insuranceclaimproperties> insurancedocs { get; set; }

        public List<insuranceclaimcheckerProperties> droplist { get; set; }

    }
    public class hospialClaimCheckerFetchdataResponse : BaseResponse
    {


        public List<insuranceclaimcheckerProperties> droplist { get; set; }

    }
    public class ClaimCheckerinsertResponse : BaseResponse
    {

    }

    public class hospitalclaimviewerResponse : BaseResponse
    {
        public List<hospitalclaimdocumentproperties> HospitalClaimview { get; set; }
        public List<insuranceclaimproperties> InsuranceClaimView { get; set; }
    }
}
