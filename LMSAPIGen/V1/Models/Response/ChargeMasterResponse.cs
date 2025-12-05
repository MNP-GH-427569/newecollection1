using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class ChargeMasterResponse:BaseResponse
    {
        public List<ChargeMasterProperties> chargeList { get; set; }
        public List<CommonMasterProperties> statusList { get; set; }
        public List<ProductMasterProperties> productList { get; set; }
        public List<CommonMasterProperties> chargeNatureList { get; set; }
        public List<AccountSearchProperties> accountNoList { get; set; }
    }
}
