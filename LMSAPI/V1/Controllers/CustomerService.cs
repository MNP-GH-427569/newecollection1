using Microsoft.AspNetCore.Mvc;
using LMSAPI.V1.BLL;
using System;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.Models.Request;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/ServiceDesk")]
    public class CustomerService : ControllerBase
    {
        [HttpGet("ServiceGetLoanData")]
        public ActionResult<CustomerServiceResponse> getLoanData([FromQuery]CustomerServiceRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerservicemanager = new CustomerServiceManager();
                return Ok(customerservicemanager.ServiceGetLoanData(loanSearchRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("CustomerServiceUpdate")]
        public ActionResult<CustomerServiceUpdateResponse> CustomerServiceUpdate([FromBody]CustomerServiceUpdateRequest UpdateRequest)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerservicemanager = new CustomerServiceManager();
                return Ok(customerservicemanager.CustomerServiceUpdate(UpdateRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("CustomerServiceUpdateAuthor")]
        public ActionResult<CustomerServiceUpdateAuthorResponse> CustomerServiceUpdateAuthor([FromBody]CustomerServiceUpdateAuthorRequest UpdateRequest)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerservicemanager = new CustomerServiceManager();
                return Ok(customerservicemanager.CustomerServiceUpdateAuthor(UpdateRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GetCustomerUpdatedDetails")]
        public ActionResult<GetCustomerUpdatedDetailsResponse> GetCustomerUpdatedDetails([FromQuery]GetCustomerUpdatedDetailsRequest getCustomerUpdatedDetailsRequest)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerServiceManager = new CustomerServiceManager();
                return Ok(customerServiceManager.GetCustomerUpdatedDetails(getCustomerUpdatedDetailsRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }





        [HttpPost("CommunicationUpdateMaker")]
        public ActionResult<CommunicationUpdateMakerResponse> CommunicationUpdateMaker([FromBody]CommunicationUpdateMakerRequest UpdateRequest)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerservicemanager = new CustomerServiceManager();
                return Ok(customerservicemanager.CommunicationUpdateMaker(UpdateRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("CustomerCommunicationUpdateAuthor")]
        public ActionResult<CustomerCommunicationUpdateAuthorResponse> CustomerCommunicationUpdateAuthor([FromBody]CustomerServiceCommunicationUpdateAuthorRequest UpdateRequest)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerservicemanager = new CustomerServiceManager();
                return Ok(customerservicemanager.CustomerCommunicationUpdateAuthor(UpdateRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpGet("GetCommunicationUpdatedDetails")]
        public ActionResult<GetCommunicationUpdateResponse> GetCommunicationUpdatedDetails([FromQuery]GetCommunicationUpdateRequest getCommunicationUpdateRequest)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerServiceManager = new CustomerServiceManager();
                return Ok(customerServiceManager.GetCommunicationUpdatedDetails(getCommunicationUpdateRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("CustomerServiceCustomerAddressUpdate")]
        public ActionResult<CustomerAddressUpdateResponse> CustomerAddressUpdate([FromBody]CustomerAddressUpdateRequest UpdateRequest)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerservicemanager = new CustomerServiceManager();
                return Ok(customerservicemanager.CustomerAddressUpdate(UpdateRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("CustomerAddressUpdateAuthor")]
        public ActionResult<CustomerAddressUpdateAuthorResponse> CustomerAddressUpdateAuthor([FromBody]CustomerAddressUpdateAuthorRequest UpdateRequest)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerservicemanager = new CustomerServiceManager();
                return Ok(customerservicemanager.CustomerAddressUpdateAuthor(UpdateRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpGet("GetCustomerAddressUpdateDetails")]
        public ActionResult<GetCustomerAddressUpdateResponse> GetCustomerAddressUpdateDetails([FromQuery]GetCustomerAddressUpdateRequest getCustomerAddressUpdateRequest)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerServiceManager = new CustomerServiceManager();
                return Ok(customerServiceManager.GetCustomerAddressUpdateDetails(getCustomerAddressUpdateRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }






        [HttpPost("CommunicationBlk_Unblk_Create")]
        public ActionResult<CommunicationBlkUnblkResponse> CommunicationBlk_Unblk_Create([FromBody]CommunicationBlkUnblkRequest Request)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerservicemanager = new CustomerServiceManager();
                return Ok(customerservicemanager.CommunicationBlk_Unblk_Create(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("CommunicationBlk_Unblk_Author")]
        public ActionResult<CommunicationBlkUnblkAuthorResponse> CommunicationBlk_Unblk_Author([FromBody]CommunicationBlkUnblkAuthorRequest Request)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerservicemanager = new CustomerServiceManager();
                return Ok(customerservicemanager.CommunicationBlk_Unblk_Author(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GetCommunicationBlk_Unblk")]
        public ActionResult<GetCommunicationBlk_UnblkResponse> GetCommunicationBlk_Unblk([FromQuery]GetCommunicationBlk_UnblkRequest getCommunicationBlk_UnblkRequest)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager objcustomerManager = new CustomerServiceManager();
                return Ok(objcustomerManager.GetCommunicationBlk_Unblk(getCommunicationBlk_UnblkRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("CustomerAddressDetails")]
        public ActionResult<CustomerAddressDetailsResponse> CustomerAddressDetails([FromQuery]CustomerAddressDetailsRequest Request)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerservicemanager = new CustomerServiceManager();
                return Ok(customerservicemanager.CustomerAddressDetails(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpGet("GetCustomerDetails")]
        public ActionResult<GetCustomerDetailsResponse> GetCustomerDetails([FromQuery]GetCustomerDetailsRequest Request)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerservicemanager = new CustomerServiceManager();
                return Ok(customerservicemanager.GetCustomerDetails(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }





        [HttpGet("GetAllCollateralDetails")]
        public ActionResult<GetAllCollateralDetailsResponse> GetAllCollateralDetails([FromQuery]GetAllCollateralDetailsRequest Request)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerservicemanager = new CustomerServiceManager();
                return Ok(customerservicemanager.GetAllCollateralDetails(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("CollateralUpdateMaker")]
        public ActionResult<CollataralUpdateResponse> CollateralUpdateMaker([FromBody]CollataralUpdateRequest Request)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerservicemanager = new CustomerServiceManager();
                return Ok(customerservicemanager.CollateralUpdateMaker(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("CollateralUpdateAuthor")]
        public ActionResult<CollataralUpdateAuthorResponse> CollateralUpdateAuthor([FromBody]CollataralUpdateAuthorRequest Request)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerservicemanager = new CustomerServiceManager();
                return Ok(customerservicemanager.CollateralUpdateAuthor(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GetUpdatedCollateral")]
        public ActionResult<GetUpdatedCollateralResponse> GetUpdatedCollateral([FromQuery]GetUpdatedCollateralRequest CollateralRequest)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager objcustomerManager = new CustomerServiceManager();
                return Ok(objcustomerManager.GetUpdatedCollateral(CollateralRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("SOALoanDetails")]
        public ActionResult<SOALoanDetailsResponse> SOALoanDetails([FromQuery]SOALoanDetailsRequest sOALoanDetailsRequest)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerServiceManager = new CustomerServiceManager();
                return Ok(customerServiceManager.SOALoanDetails(sOALoanDetailsRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("SendEmail")]
        public ActionResult<SendMailResponse> SendEmail([FromBody]SendMailRequest request)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerservicemanager = new CustomerServiceManager();
                return Ok(customerservicemanager.SendMail(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpGet("GetAllStatus")]
        public ActionResult<GetAllStatusResponse> GetAllStatus([FromQuery]GetAllStatusRequest getCustomerUpdatedDetailsRequest)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerServiceManager = new CustomerServiceManager();
                return Ok(customerServiceManager.GetAllStatus(getCustomerUpdatedDetailsRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GetInstChargeDetails")]
        public ActionResult<GetInstChargeDetailsResponse> GetInstChargeDetails([FromQuery]GetInstChargeDetailsRequest Request)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerServiceManager = new CustomerServiceManager();
                return Ok(customerServiceManager.GetInstChargeDtl(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpGet("GetPaymentViewerDtl")]
        public ActionResult<PaymentViewerResponse> GetPaymentViewerDtl([FromQuery]PaymentViewerRequest Request)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerServiceManager = new CustomerServiceManager();
                return Ok(customerServiceManager.GetPaymentViewerDtl(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpGet("GetBlkUnblkReport")]
        public ActionResult<GetBlkUnblkReportResponse> GetBlkUnblkReport([FromQuery]GetBlkUnblkReportRequest Request)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerServiceManager = new CustomerServiceManager();
                return Ok(customerServiceManager.GetBlkUnblkReport(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("customdfy")]
        public ActionResult<customerModifyResponse> CustomerModifyReort([FromQuery]customerModifyRequest CustRequest)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerServiceManager = new CustomerServiceManager();
                return Ok(customerServiceManager.customdfy(CustRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("CustomUpdate")]
        public ActionResult<CustomerUpdateingResponce> CustomerUpdateReport([FromBody]CustomerUpdateingRequest request)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerServiceManager = new CustomerServiceManager();
                return Ok(customerServiceManager.customUpdate(request));

            }
            else
            {
                return BadRequest(ModelState);

            }
        }

        [HttpPost("FirstCutSumpurk")]
        public ActionResult<FirstCutSumparkResponse> FirstCutSumpurk([FromBody]FirstCutSumparkRequest request)
        {
            if (ModelState.IsValid)
            {
                CustomerServiceManager customerServiceManager = new CustomerServiceManager();
                return Ok(customerServiceManager.FirstCutSumpurk(request));

            }
            else
            {
                return BadRequest(ModelState);

            }
        }

    }
}
