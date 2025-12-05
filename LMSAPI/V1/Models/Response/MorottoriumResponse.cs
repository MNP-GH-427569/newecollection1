using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;

namespace LMSAPI.V1.Models.Response
{
    public class MorottoriumResponse : BaseResponse
    {   
        public List<MorottoriumProperties> morotoriumDataList;
    }
    public class MorottoriumPostResponse : BaseResponse
    {
        public string message { get; set; }

        public string errorStatus { get; set; }
    }
    public class MorottoriumGetResponse : BaseResponse
    {      
        public string message { get; set; }
        public List<MorotoriumDetailsProperties> morotoriumDataList;
    }
    public class getMorottoriumDataforEntryResponse : BaseResponse
    {
        public string message { get; set; }
        public List<getMorottoriumDataforEntryPrperties> morotoriumDataList;
    }
    public class getMorottoriumDataforApprovalResponse : BaseResponse
    {
        public string message { get; set; }
        public List<getMorottoriumDataforApprovalPrperties> morotoriumDataList;
    }

}
