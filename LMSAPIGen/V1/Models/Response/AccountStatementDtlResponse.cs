using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class AccountStatementDtlResponse : BaseResponse
    {
        public List<AccountStatementDtlProperties> accountStmtList;
        public List<CustomerDataProperties> customerDataList;
        public List<AccountStatementProperties> accountStmtDtlList;
        public List<DisbursementProperties> disbursementList;
        public List<CollateralProperties> collateralList;
        public List<LoanInstDetailsProperties> loanInstDtlList;
        public List<LoanDetailsProperties> loanDtlList;
        public List<LoanDataProperties> loanDataList;
    }
}
