using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class DDFRepaymentResponse : BaseResponse
    {
        public List<DDFRepaymentProperties> list { get; set; }

    }
    public class GetDDFRepaymentScheduleResponse : BaseResponse
    {
        public string outputMessage { get; set; }

        public List<GetDDFRepaymentScheduleProperties> ddfList { get; set; }
    }
    public class GetDDFgetAllLoanResponse : BaseResponse
    {
        public List<GetDDFgetAllLoanProperties> AllList { get; set; }
    }
    public class DDFExistingRepaymentResponse : BaseResponse
    {
        public List<DDFExistingRepaymentProperties> list { get; set; }
    }
    public class xlBulkUploadResponse : BaseResponse
    {
        public string outputMessage { get; set; }
    }
    public class ddfBulkUploadResponse : BaseResponse
    {
        public List<DDFRepaymentProperties> list { get; set; }
        public List<ddfparamsProperties> param { get; set; }
        public List<ddfBulkUploadProperties> bulklist { get; set; }
        public string outputMessage { get; set; }
    }
    public class GetDDFResponse : BaseResponse
    {
        public string outputMessage { get; set; }
        public List<GetDDFdetailsProperties> getlist { get; set; }
    }


}





