using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Response
{
    public class GoldbackResponse : BaseResponse
    {
        public List<GoldbackProperties> goldbackListRqstSearch { get; set; }

    }


    public class GoldTractorResponse : BaseResponse
    {
        public decimal actual_mmr { get; set; }
        public decimal balance_mmr { get; set; }

    }

    public class InstallmentGBMakerGetResponse: BaseResponse
    {
        public List<InstallmentGBMakerGetProperties> List { get; set; }
    }
    public class GbSearchApprovalResponse : BaseResponse
    {
        public List<ApprovalProperties> goldbackList { get; set; }
    }



   
        public class GoldTractorRepaymentResponse : BaseResponse
        {
            public List<GoldTracterRepaymentProperties> repaymentList { get; set; }


        }




    public class RepayResponse : BaseResponse
    {
        public List<RepayProperties> repayList { get; set; }
        public decimal tenure { get; set; }

    }


}
