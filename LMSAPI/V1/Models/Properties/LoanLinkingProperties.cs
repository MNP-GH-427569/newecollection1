using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Properties
{
    public class LoanLinkingProperties
    {
    }
    public class GetLoanLinkingProperties
    {
        public string Loan_id { get; set; }
        public string Application_id { get; set; }
        public string Customer_id { get; set; }
        public string Customer_name { get; set; }
        public int Branch_id { get; set; }
        public string Branch_name { get; set; }
        public string Asset_id { get; set; }
        public string Asset_model_name { get; set; }
        public string Collateral_type { get; set; }
        public string Collateral_Subtype { get; set; }
        public string Manufacture_year { get; set; }
        public string Asset_category_name { get; set; }
        public string Asset_description { get; set; }
        public string remarks { get; set; }
    }
    public class GetLinkedProperties
    {

        public string primary_loan_id { get; set; }
        public string loan_linking_id { get; set; }
        public string sub_loan_id { get; set; }

        public string customer_id { get; set; }
        public string customer_name { get; set; }
        public string collateral_id { get; set; }
        public string status_id { get; set; }
        public string enter_by { get; set; }
        public int REQUEST_ID { get; set; }
        public string remarks { get; set; }
        public string loan_date { get; set; }
        public string loan_amount { get; set; }
        public string branch { get; set; }

    }

    public class DelinkProperties
    {
        public string primary_loan_id { get; set; }
        public string loan_linking_id { get; set; }
        public string sub_loan_id { get; set; }

        public string customer_id { get; set; }
        public string customer_name { get; set; }
        public string collateral_id { get; set; }
        public string status_id { get; set; }
        public string enter_by { get; set; }

        public string remarks { get; set; }
        public string loan_date { get; set; }
        public string loan_amount { get; set; }
        public string loan_Delinking_id { get; set; }

    }
}
