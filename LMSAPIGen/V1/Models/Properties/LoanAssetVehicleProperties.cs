using LMSAPIGen.V1.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Properties
{
    public class LoanAssetVehicleProperties
    {
        [JsonProperty("applicationId")]
        public int Application_Id { get; set; }
        [JsonProperty("assetId")]
        public string Asset_Id { get; set; }
        [JsonProperty("engineNumber")]
        public string Engine_Number { get; set; }
        [JsonProperty("chassisNumber")]
        public string Chassis_Number { get; set; }
        [JsonProperty("fipNumber")]
        public string FIP_Number { get; set; }
        [JsonConverter(typeof(DateFormatConverter), "MM/dd/yyyy")]
        [JsonProperty("deliveryDate")]
        public DateTime Delivery_Date { get; set; }
        [JsonProperty("registrationNumber")]
        public string Registration_Number { get; set; }
        [JsonConverter(typeof(DateFormatConverter), "MM/dd/yyyy")]
        [JsonProperty("registrationDate")]
        public DateTime Registration_Date { get; set; }
        [JsonProperty("rtoId")]
        public string RTO_Id { get; set; }
        [JsonProperty("nameRegistered")]
        public string Name_Registered { get; set; }
        [JsonConverter(typeof(DateFormatConverter), "MM/dd/yyyy")]
        [JsonProperty("registrationExpiryDate")]
        public DateTime Registration_Expiry_Date { get; set; }
        [JsonConverter(typeof(DateFormatConverter), "MM/dd/yyyy")]
        [JsonProperty("rcReceivedDate")]
        public DateTime RC_Received_Date { get; set; }
        [JsonProperty("manufactureYear")]
        public string Manufacture_Year { get; set; }
        [JsonProperty("color")]
        public string Color { get; set; }
        [JsonProperty("vehicleCapacity")]
        public string Vehicle_Capacity { get; set; }
        [JsonProperty("assetLife")]
        public int Asset_Life { get; set; }
        [JsonProperty("initialOdometerReading")]
        public int Initial_Odometer_Reading { get; set; }
        [JsonProperty("exshowroomPrice")]
        public decimal Exshowroom_Price { get; set; }
        [JsonProperty("roadTax")]
        public decimal Road_Tax { get; set; }
        [JsonProperty("rtOffice")]
        public string RT_Office { get; set; }
        [JsonProperty("Status")]
        public int status_id { get; set; }
        [JsonProperty("remarks")]
        public string remarks { get; set; }
        [JsonProperty("assetModelName")]
        public string assetModelName { get; set; }
        [JsonProperty("RcDocId")]
        public int RC_DOC_ID { get; set; }
        [JsonProperty("APPROVE_SENDBACK_IND")]
        public string APPROVE_SENDBACK_IND { get; set; }
        [JsonProperty("hypothetic_value")]
        public string hypothetic_value { get; set; }
        [JsonProperty("hypothetic_match")]
        public string hypothetic_match { get; set; }
        [JsonProperty("name_match")]
        public string name_match { get; set; }
        [JsonProperty("chassis_match")]
        public string chassis_match { get; set; }
        [JsonProperty("model_match")]
        public string model_match { get; set; }
        [JsonProperty("engine_match")]
        public string engine_match { get; set; }
        [JsonProperty("DOCUMENT")]
        public byte[] DOCUMENT { get; set; }
        [JsonProperty("DOCUMENT_EXT")]
        public string DOCUMENT_EXT { get; set; }
        [JsonProperty("DOCUMENT_NAME")]
        public string DOCUMENT_NAME { get; set; }
        [JsonProperty("DOCUMENT_TYPE")]
        public string DOCUMENT_TYPE { get; set; }
        [JsonProperty("sendback_remarks")]
        public string sendback_remarks { get; set; }
    }
}
