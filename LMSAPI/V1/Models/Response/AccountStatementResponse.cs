using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;

namespace LMSAPI.V1.Models.Response
{
    public class AccountStatementResponse : BaseResponse
    {
        public List<AccountStatementProperties> accountStmtList;
        public List<DocumentReceivedProperties> documentRcvdList;
        public List<DcoumentPendingProperties> documentPndgList;


    }
}
