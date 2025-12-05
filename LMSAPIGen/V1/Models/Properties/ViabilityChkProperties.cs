using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class ViabilityChkProperties
    {


       
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

      
        [JsonProperty("ProductID")]
        public int Product_ID { get; set; }


    
        [JsonProperty("ApplicationID")]
        public int APPLICATION_ID { get; set; }


     
        [JsonProperty("RouteName")]
        public string ROUTE_NAME { get; set; }


     
        [JsonProperty("FreightPreValent")]
        public string FREIGHT_PRE_VALANT { get; set; }


       
        [JsonProperty("Distance")]
        public int DISTANCE { get; set; }

       
        [JsonProperty("NoOfTrips")]
        public int NO_OF_TRIPS { get; set; }


       
        [JsonProperty("AvgLoadPerTrip")]
        public int AVG_LOAD_PER_TRIP { get; set; }



       
        [JsonProperty("Rate")]
        public decimal RATE { get; set; }


       
        [JsonProperty("FuelAverage")]
        public decimal FUEL_AVERAGE { get; set; }



      
        [JsonProperty("CostPerLiter")]
        public decimal COST_PER_LITER { get; set; }



      
        [JsonProperty("NoOfTyres")]
        public int NO_OF_TYRES { get; set; }

       
        [JsonProperty("CostPerTyre")]
        public decimal COST_PER_TYRE { get; set; }


      
        [JsonProperty("LifeOfNewTyre")]
        public int LIFE_OF_NEW_TYRE { get; set; }


      
        [JsonProperty("FuelCiost")]
        public decimal FUEL_COST { get; set; }


      
        [JsonProperty("TyreCost")]
        public decimal TYRE_COST { get; set; }



        [JsonProperty("DriverSalary")]
        public decimal DRIVER_SALARY { get; set; }

        [JsonProperty("CleanerSalary")]
        public decimal CLEANER_SALARY { get; set; }


        [JsonProperty("PermitCost")]
        public decimal PERMIT_COST { get; set; }


        [JsonProperty("Taxes")]
        public decimal TAXES { get; set; }


        [JsonProperty("MaintenanceChg")]
        public decimal MAINTENANCE_CHG { get; set; }


        [JsonProperty("MiscelleniousChg")]
        public decimal MISCELLENIOUS_CHG { get; set; }


    }
}
