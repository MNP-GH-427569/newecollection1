using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class FleetDetailsProperties
    {


      
        [JsonProperty("RegistrationNo")]
        public string REGISTRATION_NO { get; set; }

       
        [JsonProperty("AssetModal")]
        public string ASSET_MODAL { get; set; }

    
        [JsonProperty("MonthofMfrg")]
        public int MONTH_OF_MANUFACTURING { get; set; }


      
        [JsonProperty("YearofMfrg")]
        public int YEAR_OF_MANUFACTURING { get; set; }


      
        [JsonProperty("BodyType")]
        public string BODY_TYPE { get; set; }

       
        [JsonProperty("FinanceMode")]
        public int FINANCE_MODE { get; set; }


      
        [JsonProperty("OwnerName")]
        public string OWNER_NAME { get; set; }

        
        [JsonProperty("RelationShip")]
        public int RELATIONSHIP_BORROWER { get; set; }

        [JsonProperty("DateofOwnerShip")]
        public DateTime DATE_OF_OWNERSHIP { get; set; }


        [JsonProperty("TrackValidationMethod")]
        public int TRACK_VALIDATION_METHOD { get; set; }



        
        [JsonProperty("SOACollected")]
        public int SOA_COLLECTED { get; set; }




       
        [JsonProperty("FinancierName")]
        public string FINANCIER_NAME { get; set; }

       
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }


        
        [JsonProperty("EMIAmount")]
        public decimal EMI_AMOUNT { get; set; }


     
        [JsonProperty("RTRValidationdone")]
        public int RTR_VALIDATION_DONE { get; set; }



        [JsonProperty("EMIStartDate")]
        public DateTime EMI_START_DATE { get; set; }


        [JsonProperty("EMIEndDate")]
        public DateTime EMI_END_DATE { get; set; }

      
        [JsonProperty("Tenure")]
        public int TENURE { get; set; }


     
        [JsonProperty("InstPaid")]
        public int INST_PAID { get; set; }


    
        [JsonProperty("AverageDelay")]
        public string AVERAGE_DELAY { get; set; }


   
        [JsonProperty("PeakDelay")]
        public string PEAK_DELAY { get; set; }


      
        [JsonProperty("CRV")]
        public decimal CRV { get; set; }


      
        [JsonProperty("EligibleCRV")]
        public decimal ELIGIBLE_CRV { get; set; }


        [JsonProperty("RTR")]
        public int RTR { get; set; }


    
        [JsonProperty("FFR")]
        public string FFR { get; set; }
    }
}
