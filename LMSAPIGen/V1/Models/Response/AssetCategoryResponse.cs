using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class AssetCategoryResponse : BaseResponse
    {
        public List<AssetCategoryProperties> assetcatList { get; set; }
        public List<CommonMasterProperties> depreciationmthdList { get; set; }
        public List<ProductMasterProperties> productList { get; set; }
        public List<ManufacturerProperties> manufacturerList { get; set; }
        public List<CommonMasterProperties> statusList { get; set; }
    }
}
