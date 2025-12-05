using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class GoldbackResponse : BaseResponse
    {
        public List<GoldbackProperties> goldbackList { get; set; }

    }


    public class GoldTractorResponse : BaseResponse
    {

    }
    public class InstallmentGBMakerGetResponse : BaseResponse
    {
        public List<InstallmentGBMakerGetProperties> List { get; set; }
    }
    public class GbSearchApprovalResponse : BaseResponse
    {
        public List<ApprovalProperties> goldbackList { get; set; }



    }



    public class GoldTractorRepaymentResponse : BaseResponse
    {
        public List<GoldTractorRepaymentProperties> repaymentList { get; set; }

    }



    public class RepayResponse : BaseResponse
    {
        public List<RepayProperties> repayList { get; set; }
        public decimal tenure { get; set; }

    }


}
