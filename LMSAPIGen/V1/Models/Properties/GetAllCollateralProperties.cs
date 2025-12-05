using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class GetAllCollateralProperties
    {
        [JsonProperty("LOAN_ID")]
        public string LOAN_ID { get; set; }

        [JsonProperty("APPLICATION_ID")]
        public int APPLICATION_ID { get; set; }

        [JsonProperty("ASSET_ID")]
        public string ASSET_ID { get; set; }

        [JsonProperty("ENGINE_NUMBER")]
        public string ENGINE_NUMBER { get; set; }

        [JsonProperty("CHASSIS_NUMBER")]
        public string CHASSIS_NUMBER { get; set; }

        [JsonProperty("FIP_NUMBER")]
        public string FIP_NUMBER { get; set; }

        [JsonProperty("DELIVERY_DATE")]
        public DateTime DELIVERY_DATE { get; set; }

        [JsonProperty("REGISTRATION_NUMBER")]
        public string REGISTRATION_NUMBER { get; set; }

        [JsonProperty("REGISTRATION_DATE")]
        public DateTime REGISTRATION_DATE { get; set; }

        [JsonProperty("RTO_ID")]
        public string RTO_ID { get; set; }

        [JsonProperty("NAME_REGISTERED")]
        public string NAME_REGISTERED { get; set; }

        [JsonProperty("REGISTRATION_EXPIRY_DATE")]
        public DateTime REGISTRATION_EXPIRY_DATE { get; set; }

        [JsonProperty("RC_RECEIVED_DATE")]
        public DateTime RC_RECEIVED_DATE { get; set; }

        [JsonProperty("MANUFACTURE_YEAR")]
        public int MANUFACTURE_YEAR { get; set; }

        [JsonProperty("COLOR")]
        public string COLOR { get; set; }

        [JsonProperty("VEHICLE_CAPACITY")]
        public string VEHICLE_CAPACITY { get; set; }

        [JsonProperty("ASSET_LIFE")]
        public int ASSET_LIFE { get; set; }

        [JsonProperty("STATUS_ID")]
        public int STATUS_ID { get; set; }

        [JsonProperty("RC_APPROVED_DATE")]
        public DateTime RC_APPROVED_DATE { get; set; }

        [JsonProperty("COLLATERAL_SUB_TYPE")]
        public int COLLATERAL_SUB_TYPE { get; set; }

        [JsonProperty("ASSET_TYPE")]
        public string ASSET_TYPE { get; set; }

        [JsonProperty("FINANCE_MODE")]
        public string FINANCE_MODE { get; set; }

        [JsonProperty("ASSET_REFERENCE_NUMBER")]
        public string ASSET_REFERENCE_NUMBER { get; set; }

        [JsonProperty("ASSET_CATEGORY")]
        public int ASSET_CATEGORY { get; set; }

        [JsonProperty("MANUFACTURER")]
        public int MANUFACTURER { get; set; }

        [JsonProperty("ASSET_MODEL")]
        public int ASSET_MODEL { get; set; }

        [JsonProperty("ASSET_DESCRIPTION")]
        public string ASSET_DESCRIPTION { get; set; }

        [JsonProperty("ASSET_COST")]
        public int ASSET_COST { get; set; }

        [JsonProperty("ASSET_USAGE")]
        public int ASSET_USAGE { get; set; }

        [JsonProperty("BOUGHT_FROM")]
        public string BOUGHT_FROM { get; set; }

        [JsonProperty("DEALER_ID")]
        public int DEALER_ID { get; set; }

        [JsonProperty("BOUGHT_FROM_NAME")]
        public string BOUGHT_FROM_NAME { get; set; }

        [JsonProperty("DOWN_PAYMENT_RATE")]
        public int DOWN_PAYMENT_RATE { get; set; }

        [JsonProperty("DOWN_PAYMENT_AMOUNT")]
        public int DOWN_PAYMENT_AMOUNT { get; set; }

        [JsonProperty("LOAN_AMOUNT")]
        public int LOAN_AMOUNT { get; set; }

        [JsonProperty("ASSET_CLASSFICATION_ID")]
        public int ASSET_CLASSFICATION_ID { get; set; }

        [JsonProperty("BRANCH_NAME")]
        public string BRANCH_NAME { get; set; }
    }

    public class SOALoanDetailsProperties
    {

        [JsonProperty("data1")]
        public string data1 { get; set; }

        [JsonProperty("data2")]
        public string data2 { get; set; }
        [JsonProperty("data3")]
        public string data3 { get; set; }

        [JsonProperty("data4")]
        public string data4 { get; set; }
    }

    public class SOALoanDataProperties
    {

        [JsonProperty("datas")]
        public string datas { get; set; }



    }
    public class GetUpdatedCollateralProperties
    {
        [JsonProperty("LOAN_ID")]
        public string LOAN_ID { get; set; }

        [JsonProperty("ENGINE_NUMBER")]
        public string ENGINE_NUMBER { get; set; }

        [JsonProperty("CHASSIS_NUMBER")]
        public string CHASSIS_NUMBER { get; set; }

        [JsonProperty("REGISTRATION_NUMBER")]
        public string REGISTRATION_NUMBER { get; set; }


    }
}
