using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class LoanCollectionResponse : BaseResponse
    {
        public List<LoanCollectionProperties> loanCollList;
        public List<LoanStateCollProperties> loanCollStateList;
        public List<LoanBranchCollProperties> loanCollBranchList;
    }
}
