using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
namespace LMSAPIGen.V1.Models.Response
{
    public class DealerBranchResponse : BaseResponse
    {
        public List<DealerBranchProperties> dealerBranchList { get; set; }
        public List<DealerProductProperties> dealerProductList { get; set; }
        public List<DealerCreditProperties> dealerCreditList { get; set; }
        public List<DealerPartnerProperties> dealerPartnerList { get; set; }
    }
}
