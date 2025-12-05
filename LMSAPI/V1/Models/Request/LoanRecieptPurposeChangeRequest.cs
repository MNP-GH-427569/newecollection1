using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Request
{
    public class LoanRecieptPurposeChangeRequest
    {
        public int flag { get; set; }
        public string collection_id { get; set; }
        public string trans_id { get; set; }

    }
    public class PurposeUpdateRequest
    {
        public int flag { get; set; }
        public string collection_id { get; set; }
        public string trans_id { get; set; }
        public string purpose { get; set; }


    }


    public class LoanRecieptInsertRequest
    {
        public int flag { get; set; }
        public string collection_id { get; set; }
        public string trans_id { get; set; }
        public string loan_id { get; set; }
        public string customer_name { get; set; }
        public string collection_amount { get; set; }
        public string reciept_status { get; set; }
        public string collection_date { get; set; }
        public string purpose { get; set; }

        public string remark { get; set; }
        public string enter_by { get; set; }
        public string enter_name { get; set; }
        public string enter_date { get; set; }


    }


    public class GetLoanRecieptRequest
    {

        public int flag { get; set; }
        public string collection_id { get; set; }
        public string trans_id { get; set; }

    }

    public class LoanRecieptDashboardRequest
    {

        public int flag { get; set; }
        public string loan_id { get; set; }
        public string from_date { get; set; }
        public string to_date { get; set; }

    }


    public class LoanRecieptDropdownRequest
    {


    }


    public class ConfirmRequest
    {
        public int flag { get; set; }
        public string collection_id { get; set; }
        public string trans_id { get; set; }

        public string approved_by { get; set; }
        public string approved_name { get; set; }
        public string approved_remark { get; set; }
        public string purpose { get; set; }
        public int aprst { get; set; }


    }

}
