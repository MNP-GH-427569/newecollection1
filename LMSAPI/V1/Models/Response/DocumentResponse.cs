using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;

namespace LMSAPI.V1.Models.Response
{
    public class DocumentResponse:BaseResponse
    {
        public List<DocumentProperties> documentList { get; set; }
        public List<CommonMasterProperties> statusList { get; set; }
        public List<CommonMasterProperties> documentClassList { get; set; }
        public List<CommonMasterProperties> documentTypeList { get; set; }

        public List<DocumentCategoryProperties> documentcategList { get; set; }

        public List<CategoryFunctionProperties> categfuncList { get; set; }

        public List<CategoryDocumentProperties> categdocList { get; set; }
        public List<DocumentCheckProperties> categdocchkList { get; set; }
        public int docstatus;
        public string docmsg;
        public List<PDDocumentProperties> GetdocumentList { get; set; }
        public List<CustomerDetailsProperties> custList { get; set; }
        public List<PDDocumentReportProperties> pddrptlist { get; set; }
        public int cnt;
        public List<CommonMasterProperties> DocumentType { get; set; }
    }
}
