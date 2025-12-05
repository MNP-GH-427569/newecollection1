using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPIGen.V1.Models.Properties;
using APIBaseClassLibrary.V1.Models.Response;


namespace LMSAPIGen.V1.Models.Response
{
    public class WaiverResponse : BaseResponse
    {
        public List<BranchMasterProperties> branchList;
        public List<CustomerProperties> custList;
        public List<WaiverProperties> waiveList;
        public string outputMessage { get; set; }
        public int outputFlag { get; set; }
    }

    public class ReasonResponse : BaseResponse
    {
        public List<CommonReasonProperties> reasonlist;
        public string outputMessage { get; set; }
    }
    public class WaiverEntryResponse : BaseResponse
    {
        public List<WaiverEntryProperties> waiveList;
        public string outputMessage { get; set; }
        public int outputFlag { get; set; }
    }
    public class WaiverChargeResponse : BaseResponse
    {

        public string outputMessage { get; set; }
        public int ChargeAmount { get; set; }
    }
    public class WaiverPostResponse : BaseResponse
    {

        public string outputMessage { get; set; }

    }
}
