using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Request
{
    public class ViabilityChkRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]       
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]    
        [JsonProperty("ProductID")]
        public int Product_ID { get; set; }


        [Required(ErrorMessage = "Application id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage ="Please use valid application id")]
        [JsonProperty("ApplicationID")]
        public int APPLICATION_ID { get; set; }
    

        [Required(ErrorMessage = "Route name is required")]
        [StringLength(100, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid route name")]
        [JsonProperty("RouteName")]
        public string ROUTE_NAME { get; set; }

       
        [StringLength(100, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Owner name")]
        [JsonProperty("FreightPreValent")]
        public string FREIGHT_PRE_VALANT { get; set; }


        [Required(ErrorMessage = "Distance is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid distance")]
        [JsonProperty("Distance")]
        public int DISTANCE { get; set; }

        [Required(ErrorMessage = "No. of trips is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid no of trips")]
        [JsonProperty("NoOfTrips")]
        public int NO_OF_TRIPS { get; set; }


        [Required(ErrorMessage = "Average load per trip is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid average load per trip")]
        [JsonProperty("AvgLoadPerTrip")]
        public int AVG_LOAD_PER_TRIP { get; set; }



        [Required(ErrorMessage = "Rate is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("Rate")]
        public decimal RATE { get; set; }
    

        [Required(ErrorMessage = "Fuel Average is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("FuelAverage")]
        public decimal FUEL_AVERAGE { get; set; }


   
        [Required(ErrorMessage = "Cost per liter is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("CostPerLiter")]
        public decimal COST_PER_LITER { get; set; }


     
        [Required(ErrorMessage = "No. of tyre is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid no of tyre")]
        [JsonProperty("NoOfTyres")]
        public int NO_OF_TYRES { get; set; }

        [Required(ErrorMessage = "Tyre cost is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("CostPerTyre")]
        public decimal COST_PER_TYRE { get; set; }

       
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid life of new tyre")]
        [JsonProperty("LifeOfNewTyre")]
        public int LIFE_OF_NEW_TYRE { get; set; }


        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("FuelCiost")]
        public decimal FUEL_COST { get; set; }


        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("TyreCost")]
        public decimal TYRE_COST { get; set; }


 
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("DriverSalary")]
        public decimal DRIVER_SALARY { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("CleanerSalary")]
        public decimal CLEANER_SALARY { get; set; }


        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("PermitCost")]
        public decimal PERMIT_COST { get; set; }


        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("Taxes")]
        public decimal TAXES { get; set; }


        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("MaintenanceChg")]
        public decimal MAINTENANCE_CHG { get; set; }

       
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("MiscelleniousChg")]
        public decimal MISCELLENIOUS_CHG { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }

    }
}
