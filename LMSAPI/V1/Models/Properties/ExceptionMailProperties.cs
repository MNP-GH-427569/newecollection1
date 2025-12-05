using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Properties
{
    public class ExceptionMailProperties
    {
        public class GetMailReportsProperties
        {
            public string resultset { get; set; }
        }
        public class GetGroupProperties
        {
            public string groupid { get; set; }
            public string groupname { get; set; }
        }
        public class GetMailQueryProperties
        {
            public string query { get; set; }
            public string header { get; set; }
        }
        public class EmailListProperties
        {
            public string email { get; set; }
        }
        public class EmailCCListProperties
        {
            public string email { get; set; }
        }
        public class MailRequest
        {
            public string Loan_id { get; set; }
            public int Product_id { get; set; }
            public decimal Amount { get; set; }
            public int collection_id { get; set; }
        }

        public class DetailsProperties
        {
            public string loan_id { get; set; }
            public string customer_name { get; set; }
            public int loan_amount { get; set; }
            public decimal installment_amount { get; set; }
            public string due_date { get; set; }
            public string SETTLEMENT_REMARKS { get; set; }


        }
        public class MobileListProperties
        {
            public string PRIMARY_PHONE { get; set; }
        }
        public class PenalMobileListProperties
        {
            public string PRIMARY_PHONE { get; set; }
            public string LOAN_ID { get; set; }
        }

        public class PenalPartnerMobileListProperties
        {
            public string DSA_CODE { get; set; }
            public string DSA_NAME { get; set; }
            public string CONTACTNO { get; set; }
        }

    }
}
