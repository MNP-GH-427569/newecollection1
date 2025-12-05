using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class EmployerMasterProperties
    {
  
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [JsonProperty("EmployerCode")]
        public string EMPLOYER_CODE { get; set; }

        [JsonProperty("EmployerName")]
        public string EMPLOYER_NAME { get; set; }

      
        [JsonProperty("BusinessNature")]
        public int BUSINESS_NATURE { get; set; }
    
        [JsonProperty("Sector")]
        public int SECTOR { get; set; }

      
        [JsonProperty("IndustryID")]
        public int INDUSTRY_ID { get; set; }

      
        [JsonProperty("SubIndustryID")]
        public int SUB_INDUSTRY_ID { get; set; }

        
        [JsonProperty("SuperGroup")]
        public int SUPER_GROUP { get; set; }

      
        [JsonProperty("CompanyType")]
        public int COMPANY_TYPE { get; set; }

      
        [JsonProperty("EmployerCategory")]
        public int EMPLOYER_CATEGORY { get; set; }

        
        [JsonProperty("IsBaseCompany")]
        public int IS_BASE_COMPANY { get; set; }

       
        [JsonProperty("Website")]
        public string WEBSITE { get; set; }


        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }

        
        [JsonProperty("EmployerID")]
        public int EMPLOYER_ID { get; set; }


    }
}
