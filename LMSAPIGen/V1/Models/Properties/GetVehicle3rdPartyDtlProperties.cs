using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class GetVehicle3rdPartyDtlProperties
    {
        [JsonProperty("LOAN_ID")]
        public string loan_id { get; set; }

        [JsonProperty("THRD_PARTY_NAME")]
        public string THRD_PARTY_NAME { get; set; }

        [JsonProperty("MOBILE_NUMBER")]
        public string Mob_no { get; set; }

        [JsonProperty("BUISNESS")]
        public string Buisness { get; set; }

        [JsonProperty("LOCATION")]
        public string LOCATION_ { get; set; }

        [JsonProperty("STATE")]
        public string state { get; set; }

        [JsonProperty("VEHICLE_TRANSFER_DATE")]
        public string Vehicle_trnsfr_date { get; set; }

        [JsonProperty("RELATIONSHIP")]
        public string RELATIONSHIP { get; set; }

        [JsonProperty("ENTER_BY")]
        public string enter_by { get; set; }

        [JsonProperty("ENTER_DATE")]
        public string enter_date { get; set; }

        [JsonProperty("UPDATED_BY")]
        public string updated_by { get; set; }

        [JsonProperty("UPDATED_DATE")]
        public string updated_date { get; set; }

        [JsonProperty("KYC")]
        public byte[] kyc { get; set; }

        [JsonProperty("VEHICLE_PHOTO")]
        public byte[] Vehicle_photo { get; set; }

    }
}
