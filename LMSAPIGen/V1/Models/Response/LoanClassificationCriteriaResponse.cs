using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
namespace LMSAPIGen.V1.Models.Response
{
    public class LoanClassificationCriteriaResponse : BaseResponse
    {
        public List<LoanClassificationCriteriaProperties> loanClassificationCriteriaList { get; set; }
        public List<ProductMasterProperties> productList { get; set; }
        public List<CommonMasterProperties> statusList { get; set; }
        //public List<LoanClassificationProperties> loanClassList { get; set; }
        public List<CommonMasterProperties> criteriaTypeList { get; set; }
        public List<CommonMasterProperties> criteriaBasisList { get; set; }
    }
}
