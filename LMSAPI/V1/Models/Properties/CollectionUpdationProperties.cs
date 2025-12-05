using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Properties
{
    public class CollectionUpdationProperties
    {

        public string payment_mode { get; set; }

        public string LOAN_ID { get; set; }
        public string RECEIPT_DATE { get; set; }
        public string RECEIPT_NUMBER { get; set; }
        public string COLLECTION_AMOUNT { get; set; }
        public string INSTRUMENT_ID { get; set; }
        public string COLLECTED_BY { get; set; }

        public string COLLECTION_STATUS { get; set; }
        public string TRANS_ID { get; set; }

        public string ENTERED_ON { get; set; }
        public string COLLECTION_ID { get; set; }
        public string PRODUCT_ID { get; set; }

        public string CUSTOMER_NAME { get; set; }


    }

    public class CollectionUpdationStatusProperties
    {
        public string loan_id { get; set; }
        public string RECEIPT_NUMBER { get; set; }

        public string TRANS_ID { get; set; }


    }

    public class FCLProperties
    {
        public string collection_amount { get; set; }

    }
}
