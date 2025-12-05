using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Response
{
    public class GetAllCollateralDetailsResponse:BaseResponse
    {
        public List<GetAllCollateralProperties> DataList { get; set; }
        public string outputMessage { get; set; }
    }


    public class CollataralUpdateResponse : BaseResponse
    {
        public string message { get; set; }
    }

    public class CollataralUpdateAuthorResponse : BaseResponse
    {
        public string message { get; set; }
    }
    public class SendMailResponse : BaseResponse
    {
        public string message { get; set; }
    }
    
    public class GetUpdatedCollateralResponse : BaseResponse
    {
        public List<GetUpdatedCollateralProperties> dataList { get; set; }
        public string message { get; set; }
    }

}
