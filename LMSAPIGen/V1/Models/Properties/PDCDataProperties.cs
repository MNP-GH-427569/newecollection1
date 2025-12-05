using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class PDCDataProperties
    {

       
        [JsonProperty("InstNo")]
        public int INST_NO { get; set; }
        [JsonProperty("InstrumentNo")]
        public string INSTRUMENT_NUMBER { get; set; }       
        [JsonProperty("InstrumentDate")]
        public string INSTRUMMENT_DATE { get; set; }

        [JsonProperty("BankId")]
        public int BANK_ID { get; set; }
        [JsonProperty("BankName")]
        public string bank_name { get; set; }
        [JsonProperty("ChequeType")]
        public string CHEQUE_TYPE { get; set; }

        [JsonProperty("LoanId")]
        public string loan_id { get; set; }
        [JsonProperty("ApplicationId")]
        public string application_id { get; set; }
        [JsonProperty("StatusId")]
        public string STATUS_ID { get; set; }
    }
    public class PDCDataApplicationProperties
    {
        [JsonProperty("LoanId")]
        public string loan_id { get; set; }
        [JsonProperty("ApplicationId")]
        public string application_id { get; set; }
        [JsonProperty("CustomerId")]
        public string customer_id { get; set; }
        [JsonProperty("CustomerName")]
        public string Customer_name { get; set; }

        [JsonProperty("InstNo")]
        public int INST_NO { get; set; }
        [JsonProperty("InstrumentNo")]
        public string INSTRUMENT_NUMBER { get; set; }
        [JsonProperty("InstrumentDate")]
        public string INSTRUMMENT_DATE { get; set; }

        [JsonProperty("BankId")]
        public int BANK_ID { get; set; }
        [JsonProperty("ChequeType")]
        public string CHEQUE_TYPE { get; set; }
    }
}
