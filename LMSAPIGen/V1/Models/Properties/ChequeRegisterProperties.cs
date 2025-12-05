using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class ChequeRegisterProperties
    {
        [JsonProperty("FIRMID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("BRANCHID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("CHEQUENO")]
        public string CHEQUE_NO { get; set; }
        [JsonProperty("CHEQUEDATE")]
        public DateTime CHEQUE_DATE { get; set; }
        [JsonProperty("BANKNAME")]
        public string BANK_NAME { get; set; }
        [JsonProperty("CHEQUEAMOUNT")]
        public string CHEQUE_AMOUNT { get; set; }
        [JsonProperty("TRANSID")]
        public int TRANS_ID { get; set; }
        [JsonProperty("DESCRIPTON")]
        public string DESCR { get; set; }
        [JsonProperty("REFNO")]
        public string REF_NO { get; set; }


        [JsonProperty("Reason")]
        public string reason { get; set; }



        //[JsonProperty("FIRMID")]
        //public int FIRM_ID { get; set; }
        //[JsonProperty("BRANCHID")]
        //public int BRANCH_ID { get; set; }
        //[JsonProperty("CHEQUENO")]
        //public string CHEQUE_NO { get; set; }
        //[JsonProperty("CHEQUEDATE")]
        //public int CHEQUE_DATE { get; set; }
        ////[JsonProperty("STATUSID")]
        ////public int STATUS_ID { get; set; }
        ////[JsonProperty("TYPE")]
        ////public int TYPE { get; set; }
        //[JsonProperty("BANKNAME")]
        //public string BANK_NAME { get; set; }
        ////[JsonProperty("BANKCODE")]
        ////public string BANK_CODE { get; set; }
        ////[JsonProperty("TRA_DT")]
        ////public string TRA_DT { get; set; }
        ////[JsonProperty("TRANSID")]
        ////public string TRANS_ID { get; set; }
        //[JsonProperty("CHEQUEAMOUNT")]
        //public string CHEQUE_AMOUNT { get; set; }
        //[JsonProperty("DESCRIPTON")]
        //public string DESCR { get; set; }
        ////[JsonProperty("TRANSNO")]
        ////public string TRANS_NO { get; set; }
        //[JsonProperty("REFNO")]
        //public string REF_NO { get; set; }
        ////[JsonProperty("SERIALNO")]
        ////public string SERIAL_NO { get; set; }


    }
}
