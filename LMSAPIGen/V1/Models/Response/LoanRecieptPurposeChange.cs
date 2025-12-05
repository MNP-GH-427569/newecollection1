using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class LoanRecieptPurposeChangeResponse : BaseResponse
    {
        public List<LoanRecieptPurposeChangeProperties> LoanRecieptList { get; set; }

    }


    public class PurposeUpdateResponse : BaseResponse
    {

    }

    public class LoanRecieptInsertResponse : BaseResponse
    {

    }

    public class GetLoanRecieptResponse : BaseResponse
    {
        public List<GetLoanRecieptProperties> GetLoanRecieptList { get; set; }

    }

    public class LoanRecieptDashboardResponse : BaseResponse
    {
        //public List<LoanRecieptDashboardProperties> LoanRecieptDashboardList { get; set; }

    }


    public class LoanRecieptDropdownResponse : BaseResponse
    {
        public List<LoanRecieptDropdownProperties> LoanRecieptDropdownList { get; set; }




    }


    public class ConfirmResponse : BaseResponse
    {

    }

}
