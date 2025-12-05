using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class HolidayMasterProperties
    {
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("HolidayID")]
        public int HOLIDAY_ID { get; set; }
        [JsonProperty("StateID")]
        public int STATE_ID { get; set; }
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("HolidayTypeID")]
        public int HOLIDAY_TYPE_ID { get; set; }
        [JsonProperty("HolidayDescription")]
        public string HOLIDAY_DESCRIPTION { get; set; }
        [JsonProperty("HolidayDate")]
        public DateTime HOLIDAY_DATE { get; set; }
        [JsonProperty("WeeklyOffDay")]
        public int WEEKLY_OFF_DAY { get; set; }
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }  

        [JsonProperty("StateName")]
        public string STATE_NAME { get; set; }

        [JsonProperty("Holiday_Type")]
        public string HOLIDAY_TYPE { get; set; }
    }
}
