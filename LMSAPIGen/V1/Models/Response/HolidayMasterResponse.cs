using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class HolidayMasterResponse:BaseResponse
    {
        public List<HolidayMasterProperties> holidayList { get; set; }
        public List<StateMasterProperties> stateList { get; set; }
        public List<CommonMasterProperties> holidayTypeList { get; set; }
        //public List<BranchMasterProperties> branchList { get; set; }
        public List<CommonMasterProperties> statusList { get; set; }
    }
}
