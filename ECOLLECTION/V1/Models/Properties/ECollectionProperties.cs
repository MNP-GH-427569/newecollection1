using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ECOLLECTION.V1.Models.Properties
{
    public class ECollectionProperties
    {
        public string loan_id { get; set; }
        //public string customer_id { get; set; }

        public string customer_name { get; set; }
        public string current_due { get; set; }
       // public string receipt_number { get; set; }

       // public string receipt_date { get; set; }
       // public string collection_amount { get; set; }
        //public string status { get; set; }
       // public string log_date { get; set; }


       // public string trans_id { get; set; }



    }
   




    public class LoginCollectionProperties
    {
        [JsonProperty("FunctionID")]
        public int FUNCTION_ID { get; set; }
        [JsonProperty("FunctionName")]
        public string FUNCTION_NAME { get; set; }
        [JsonProperty("RouterLink")]
        public string ROUTER_LINK { get; set; }
        [JsonProperty("Href")]
        public string HREF { get; set; }
        [JsonProperty("HasSubMenu")]
        public string HAS_SUB_MENU { get; set; }
        [JsonProperty("ParentID")]
        public int PARENT_ID { get; set; }
        [JsonProperty("Icon")]
        public string ICON { get; set; }
    }



    public class ReinitiateProperties
    {
        public string loan_id { get; set; }
        public string customer_name { get; set; }
        public string reciept_date { get; set; }

        public string collection_amount { get; set; }

        public string status { get; set; }

        public string log_date { get; set; }
        public string payment_dtls { get; set; }

        public string CustId { get; set; }
        


    }

}
