using APIBaseClassLibrary.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class AssetDocumentResponse: BaseResponse
    {
        public List<AssetDocumentProperties> DocumentList { get; set; }
    }
}
