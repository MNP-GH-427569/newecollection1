using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class ReschedulingResponse:BaseResponse
    {
        public List<CustLoanProperties> loanDataList { get; set; }
        public List<ReschedulingProperties> instScheduleList { get; set; }
        public string outputMessage { get; set; }
        public decimal TENURE { get; set; }
        public decimal ROI { get; set; }
        public decimal EMI_AMOUNT { get; set; }
        public List<CustRescheduleLoanProperties> RescheduleDataList { get; set; }
        //public decimal Net_Outstanding { get; set; }
        //public string Maturity_Date { get; set; }
    }
    public class LoadReschedulingResponse : BaseResponse
    {
        public List<CommonMasterProperties> restructuringModeList { get; set; }
        public List<CommonMasterProperties> searchByList { get; set; }
    }
    public class getRescheduledetailsForEntryResponse : BaseResponse
    {
        public List<getRescheduledetailsForEntryProperties> RescheduleList { get; set; }
    }
    public class getReschedulecancelForEntryResponse : BaseResponse
    {
        public List<getReschedulecancelForEntryProperties> RescheduleList { get; set; }
    }


    public class ReschedulingEmiLoadDtlResponse : BaseResponse
    {
        public List<CommonMasterProperties> emirestructuringModeList { get; set; }
        public List<CommonMasterProperties> emisearchByList { get; set; }
    }
    public class ReschedulingROILoadDtlResponse : BaseResponse
    {
        public List<CommonMasterProperties> roirestructuringModeList { get; set; }
        public List<CommonMasterProperties> roisearchByList { get; set; }
    }
    public class getEmiReschedulecancelForEntryResponse : BaseResponse
    {
        public List<getEmiReschedulecancelForEntryProperties> emiRescheduleList { get; set; }
    }
    public class getROIReschedulecancelForEntryResponse : BaseResponse
    {
        public List<getROIReschedulecancelForEntryProperties> roiRescheduleList { get; set; }
    }

    public class getEmiRescheduledetailsForEntryResponse : BaseResponse
    {
        public List<getEmiRescheduledetailsForEntryProperties> EmiRescheduleList { get; set; }
    }
    public class getROIRescheduledetailsForEntryResponse : BaseResponse
    {
        public List<getROIRescheduledetailsForEntryProperties> RoiRescheduleList { get; set; }
    }
    public class EmiReschedulingResponse : BaseResponse
    {
        public List<CustLoanProperties> loanDataList { get; set; }
        public List<ReschedulingProperties> instScheduleList { get; set; }
        public string outputMessage { get; set; }
        public decimal TENURE { get; set; }
        public decimal ROI { get; set; }
        public decimal EMI_AMOUNT { get; set; }
        public List<CustRescheduleLoanProperties> RescheduleDataList { get; set; }
        //public decimal Net_Outstanding { get; set; }
        //public string Maturity_Date { get; set; }
    }
    public class ROIReschedulingResponse : BaseResponse
    {
        public List<CustLoanProperties> loanDataList { get; set; }
        public List<ReschedulingProperties> instScheduleList { get; set; }
        public string outputMessage { get; set; }
        public decimal TENURE { get; set; }
        public decimal ROI { get; set; }
        public decimal EMI_AMOUNT { get; set; }
        public List<CustRescheduleLoanProperties> RescheduleDataList { get; set; }
        //public decimal Net_Outstanding { get; set; }
        //public string Maturity_Date { get; set; }
    }
}
