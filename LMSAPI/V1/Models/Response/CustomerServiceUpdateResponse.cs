using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Response
{
    public class CustomerServiceUpdateResponse:BaseResponse
    {
        public string message { get; set; }
    }

    public class CustomerServiceUpdateAuthorResponse : BaseResponse
    {
        public string message { get; set; }
    }

    public class CustomerCommunicationUpdateAuthorResponse : BaseResponse
    {
        public string message { get; set; }
    }

    public class GetCommunicationUpdateResponse : BaseResponse
    {
        public List<GetCommunicationUpdateProperties> dataList { get; set; }
        public string message { get; set; }
    }


    public class GetCustomerUpdatedDetailsResponse : BaseResponse
    {
        public List<GetCustomerUpdatedDetailsProperties> dataList { get; set; }
        public string message { get; set; }

    }

    public class GetAllStatusResponse : BaseResponse
    {
        //public List<GetAllStatusResponseProperties> dataList { get; set; }
        public List<GetAllStatusResponseProperties2> dataList2 { get; set; }


       
        public string collataral_update_status { get; set; }
     
        public string com_blk_unblk_status { get; set; }
 
        public string action { get; set; }

       

   


    }

    public class GetBlkUnblkReportResponse: BaseResponse
    {
        public List<GetBlkUnblkReportProperties> dataList { get; set; }
        public string message { get; set; }


    }

    public class GetInstChargeDetailsResponse:BaseResponse
    {
        public List<GetInstChargeDetailsProperties> dataList { get; set; }
        public List<GetInstChargeDetailsProperties2> dataList2 { get; set; }
        public List<GetEmployeeDetailsProperties> dataList3 { get; set; }


        public string message { get; set; }
    }

    public class CommunicationUpdateMakerResponse : BaseResponse
    {
        public string message { get; set; }    
    }

    public class PaymentViewerResponse : BaseResponse
    {
        public string message { get; set; }
        public List<PaymentViewerProperties> dataList { get; set; }
    }


    public class CustomerAddressUpdateAuthorResponse : BaseResponse
    {
        public string message { get; set; }
    }




    public class CommunicationBlkUnblkResponse : BaseResponse
    {
        public string message { get; set; }
    }

    

    public class CommunicationBlkUnblkAuthorResponse : BaseResponse
    {
        public string message { get; set; }
    }



}
