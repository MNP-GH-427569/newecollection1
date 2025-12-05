using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
namespace LMSAPIGen.V1.Models.Response
{
    public class AssetModelResponse : BaseResponse
    {
        public List<AssetModelProperties> assetModelList { get; set; }
        public List<AssetModelDtlProperties> assetModelDtlList { get; set; }
        public List<AssetModelBranchProperties> assetModelBranchList { get; set; }
        public List<ProductMasterProperties> productList { get; set; }
        public List<ManufacturerProperties> manufacturerList { get; set; }     
        public List<CommonMasterProperties> statusList { get; set; }
        public int ManufacturingYearCnt { get; set; }
    }
}
