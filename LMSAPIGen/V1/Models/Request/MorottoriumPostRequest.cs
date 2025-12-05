using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class MorottoriumPostRequest
    {
        public int FIRM_ID { get; set; }

        public string LOAN_ID { get; set; }

        public int BRANCH_ID { get; set; }

        public int MODULE_ID { get; set; }

        public int PRODUCT_ID { get; set; }

        public DateTime MORATORIUM_FROM { get; set; }

        public DateTime MORATORIUM_TO { get; set; }

        public string REASON_FOR_MORATORIUM { get; set; }

        public int MORATORIUM_DAYS { get; set; }

        public int STATUS { get; set; }

        public string USER_ID { get; set; }
        public string REMARKS { get; set; }

        public string DEC_REASON { get; set; }
    }
    public class MorottoriumGetRequest
    {
        public int branchID { get; set; }
        public int firmID { get; set; }
        public int STATUS { get; set; }

        public string APPLICATION_ID { get; set; }


    }
    public class MorottoriumSaveRequest
    {
        public int FIRM_ID { get; set; }
        public string LOAN_ID { get; set; }
        public int BRANCH_ID { get; set; }
        public int MODULE_ID { get; set; }
        public int PRODUCT_ID { get; set; }
        public string CUSTOMER_NAME { get; set; }
        public string TRANSACTION_DATE { get; set; }
        public string RESHEDULING_EFFECTIVE_DATE { get; set; }
        public string INSTALLMENT_PLAN { get; set; }
        public string FREQUENCY { get; set; }
        public string TREATMENT_TYPE { get; set; }
        public string NO_OF_INSTALLMENT { get; set; }
        public string CHARGES { get; set; }
        public string TREATMENT_DETAILS { get; set; }
        public string INSTALLMENT_AMOUNT { get; set; }
        public string REASON { get; set; }
        public int STATUS { get; set; }
        public string USER_ID { get; set; }
        public string FLAG { get; set; }
        public string attachement { get; set; }
        public string attachement_Ext { get; set; }
        public string attachement_type { get; set; }
        public string attachementName { get; set; }
        public string morottorium_id { get; set; }
    }

    public class getMorottoriumDataforEntryRequest
    {
        public string branch_id { get; set; }
        public string firm_id { get; set; }
        public string product_id { get; set; }
        public string loan_id { get; set; }
    }
    public class PostMorottoriumApprovalRequest
    {
        public int branch_id { get; set; }
        public int firm_id { get; set; }
        public int product_id { get; set; }
        public string loan_id { get; set; }
        public string morottorium_id { get; set; }
        public int flag { get; set; }
        public string UserId { get; set; }
    }
}
