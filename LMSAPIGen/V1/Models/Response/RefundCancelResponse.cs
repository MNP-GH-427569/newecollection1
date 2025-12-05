using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class RefundCancelResponse : BaseResponse
    {
    }
    public class GetLoanDetailsForRefundCancelResponse : BaseResponse
    {
        public List<GetLoanDetailsForRefundCancelProperties> loanlist { get; set; }
    }
    public class GetLoansForRefundCancelApprovalResponse : BaseResponse
    {
        public List<GetLoansForRefundCancelApprovalProperties> loanlists { get; set; }
        public RefundCancelDocProperties RefundCancelDocument { get; set; }
    }
}
