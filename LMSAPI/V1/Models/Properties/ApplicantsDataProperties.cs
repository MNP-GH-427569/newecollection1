using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Properties
{
    public class ApplicantsDataProperties
    {
        [JsonProperty("applicationId")]
        public int Application_Id { get; set; }
        [JsonProperty("applicantType")]
        public string Applicant_Type { get; set; }
        [JsonProperty("custId")]
        public string Cust_Id { get; set; }
        [JsonProperty("gstApplicable")]
        public string GST_Applicable { get; set; }
        [JsonProperty("gstin")]
        public string GSTIN { get; set; }
        [JsonProperty("addressId")]
        public int Address_Id { get; set; }
        [JsonProperty("enterBy")]
        public string Enter_By { get; set; }
        [JsonProperty("enterDate")]
        public DateTime Enter_Date { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("applicantTypeId")]
        public string Applicant_Type_Id { get; set; }
        [JsonProperty("relationshipDescr")]
        public string Relationship_Descr { get; set; }
        [JsonProperty("phoneNo")]
        public string Phone_No { get; set; }
        [JsonProperty("age")]
        public int Age { get; set; }
        [JsonProperty("maturity_Age")]
        public int Maturity_Age { get; set; }
        [JsonProperty("tdsCategoryDescr")]
        public string Tds_Category_Descr { get; set; }


    }
}
