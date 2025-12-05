using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;

namespace LMSAPI.V1.Models.Response
{
    public class DueDateChangeResponse : BaseResponse
    {

      
        public string outputMessage { get; set; }
        public int EMI_DAY { get; set; }
    }
    public class DueDateChangeGapDaysResponse : BaseResponse
    {
        public string outputMessage { get; set; }
        public decimal Gap_Days_Interest { get; set; }
        public decimal Gap_Days { get; set; }
        public DateTime Next_Due_Date { get; set; }

    }
    public class DueDateChangePostResponse : BaseResponse
    {
        public string outputMessage { get; set; }
        

    }
    public class DueDateChangeGetApprovalResponse : BaseResponse
    {
        
        public List<DueDateChangeGetApprovalProperties> DueDateChangeGetApprovalList { get; set; }
        public string outputMessage { get; set; }
       
    }
    public class DueDateChangeGapDaysInterestResponse : BaseResponse
    {
        public List<DueDateChangeGapDaysInterestProperties> DateList { get; set; }
    }

    public class BlkDueDateChangePostResponse : BaseResponse
    {
        public string outputMessage { get; set; }

        public List<duedateBulkUploadProperties> DueDateList { get; set; }

        public List<app_bulkProperties> appList { get; set; }



    }
    public class xlDueDateBulkUploadResponse : BaseResponse
    {
        public string outputMessage { get; set; }
    }

}
