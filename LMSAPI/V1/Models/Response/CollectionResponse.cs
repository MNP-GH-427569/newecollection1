using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;

namespace LMSAPI.V1.Models.Response
{
    public class CollectionResponse : BaseResponse
    {
        public string outputMessage { get; set; }
    }

    public class InstallmentDtlResponse : BaseResponse
    {
        public List<InstallmentDtlProperties> instDetailsList;

    }
    public class CollectionBulkResponse : BaseResponse
    {
        public List<CollectionBulkPropoerties> bulkPropoerties { get; set; }
        public string outputMessage { get; set; }
    }
    public class CollectionGetApprovalResponse :BaseResponse
    {
        public string outputMessage { get; set; }
        public List<SettlementtDtlProperties> SettlementList;
        public List<WaiverBifuricationProperties> loanDataList;
        public List<loansettleadditionalchargeProperties> loanChargeList;
    }
    public class CollectionApprovalResponse : BaseResponse
    {
        public string outputMessage { get; set; }
      

    }
    public class getLoanSettleWaiverBifuricationResponse : BaseResponse
    {
        public List<WaiverBifuricationProperties> loanDataList;
      
    }
    public class getLoanSettleAdditionalChargeResponse : BaseResponse
    {
        public List<loansettleadditionalchargeProperties> AdditionalChargeList;

    }
}
