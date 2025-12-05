using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;

namespace LMSAPI.V1.Models.Response
{
    public class DocumentChkLstResponse:BaseResponse
    {
        public List<DocumentChkLstProperties> documentChkList { get; set; }
        public List<CommonMasterProperties> statusList { get; set; }
        public List<ProductMasterProperties> productList { get; set; }   
    }
}
