using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Utilities;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/ServiceDesk")]
    public class CustomerService:Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("ServiceGetLoanData")]
        public ActionResult<CustomerServiceResponse> getLoanData([FromQuery]CustomerServiceRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                //string token = HttpContext.Request.Headers["Authorization"];

                //string[] value = token.Split("QCMkJV4mKg");
                //string key = value[1];

                string srchtype = generalUtility.DecryptPassword(loanSearchRequest.SEARCH_TYPE);
                string srchtdata = generalUtility.DecryptPassword(loanSearchRequest.SEARCH_DATA);
                string firmid = generalUtility.DecryptPassword(loanSearchRequest.FIRM_ID);
                string applicanttype = generalUtility.DecryptPassword(loanSearchRequest.APPLICANT_TYPE);
                string product = generalUtility.DecryptPassword(loanSearchRequest.PRODUCT_ID);
                string functionid = generalUtility.DecryptPassword(loanSearchRequest.FUNCTION_ID);
                string cusomertype = generalUtility.DecryptPassword(loanSearchRequest.CUSTOMER_TYPE);




                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/ServiceGetLoanData?SEARCH_TYPE=" + srchtype + "&SEARCH_DATA=" + srchtdata + "&FIRM_ID=" +Convert.ToInt32( firmid) + "&PRODUCT_ID=" +Convert.ToInt32( product) + "&FUNCTION_ID=" +Convert.ToInt32( functionid) + "&CUSTOMER_TYPE=" + cusomertype + "&APPLICANT_TYPE=" + applicanttype;
                //CustomerServiceResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CustomerServiceResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                //if (nwresponsee.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }

        }


        [HttpPost("CustomerServiceUpdate")]
        public ActionResult<CustomerServiceUpdateResponse> CustomerServiceUpdate([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/CustomerServiceUpdate";
                //var token = HttpContext.Request.Headers["Authorization"];

                //CustomerServiceUpdateResponse response = generalUtility.InvokePostHttpClient<CustomerServiceUpdateResponse, CustomerServiceUpdateRequest>(UpdateRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                //if (response.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("CustomerServiceUpdateAuthor")]
        public ActionResult<CustomerServiceUpdateAuthorResponse> CustomerServiceUpdateAuthor([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/CustomerServiceUpdateAuthor";
                //var token = HttpContext.Request.Headers["Authorization"];

                //CustomerServiceUpdateAuthorResponse response = generalUtility.InvokePostHttpClient<CustomerServiceUpdateAuthorResponse, CustomerServiceUpdateAuthorRequest>(UpdateRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                //if (response.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(response);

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
                //string token = HttpContext.Request.Headers["Authorization"];

                //string[] value = token.Split("QCMkJV4mKg");
                //string key = value[1];
                string custid = generalUtility.DecryptPassword(getCustomerUpdatedDetailsRequest.CUST_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/GetCustomerUpdatedDetails?&CUST_ID=" + custid + "";
                //GetCustomerUpdatedDetailsResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetCustomerUpdatedDetailsResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                //if (nwresponsee.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("CommunicationUpdateMaker")]
        public ActionResult<CommunicationUpdateMakerResponse> CommunicationUpdateMaker([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
               // var token = HttpContext.Request.Headers["Authorization"];

                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/CommunicationUpdateMaker";
                //CommunicationUpdateMakerResponse response = generalUtility.InvokePostHttpClient<CommunicationUpdateMakerResponse, CommunicationUpdateMakerRequest>(UpdateRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                //if (response.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("CustomerCommunicationUpdateAuthor")]
        public ActionResult<CustomerCommunicationUpdateAuthorResponse> CustomerCommunicationUpdateAuthor([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                //var token = HttpContext.Request.Headers["Authorization"];
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/CustomerCommunicationUpdateAuthor";
                //CustomerCommunicationUpdateAuthorResponse response = generalUtility.InvokePostHttpClient<CustomerCommunicationUpdateAuthorResponse, CustomerServiceCommunicationUpdateAuthorRequest>(UpdateRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                //if (response.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GetCommunicationUpdatedDetails")]

        public ActionResult<GetCommunicationUpdateResponse> CustomerAddressDetails([FromQuery]GetCommunicationUpdateRequest getCommunicationUpdateRequest)
        {
            if (ModelState.IsValid)
            {
                //string token = HttpContext.Request.Headers["Authorization"];

                //string[] value = token.Split("QCMkJV4mKg");
                //string key = value[1];
                string custid = generalUtility.DecryptPassword(getCommunicationUpdateRequest.CUST_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/GetCommunicationUpdatedDetails?&CUST_ID=" + custid + "";
                //GetCommunicationUpdateResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetCommunicationUpdateResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                //if (nwresponsee.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("CommunicationBlk_Unblk_Create")]
        public ActionResult<CommunicationBlkUnblkResponse> CommunicationBlk_Unblk_Create([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/CommunicationBlk_Unblk_Create";
               // var token = HttpContext.Request.Headers["Authorization"];

                //CommunicationBlkUnblkResponse response = generalUtility.InvokePostHttpClient<CommunicationBlkUnblkResponse, CommunicationBlkUnblkRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                //if (response.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("CommunicationBlk_Unblk_Author")]
        public ActionResult<CommunicationBlkUnblkAuthorResponse> CommunicationBlk_Unblk_Author([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                //var token = HttpContext.Request.Headers["Authorization"];

                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/CommunicationBlk_Unblk_Author";
                //CommunicationBlkUnblkAuthorResponse response = generalUtility.InvokePostHttpClient<CommunicationBlkUnblkAuthorResponse, CommunicationBlkUnblkAuthorRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                //if (response.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(response);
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
                //string token = HttpContext.Request.Headers["Authorization"];

                //string[] value = token.Split("QCMkJV4mKg");
                //string key = value[1];
                string loanid = generalUtility.DecryptPassword(getCommunicationBlk_UnblkRequest.LOAN_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/GetCommunicationBlk_Unblk?&LOAN_ID=" + loanid;
                //GetCommunicationBlk_UnblkResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetCommunicationBlk_UnblkResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                //if (nwresponsee.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("CustomerAddressDetails")]
        public ActionResult<CustomerAddressDetailsResponse> CustomerAddressDetails([FromQuery]CustomerAddressDetailsRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                //string token = HttpContext.Request.Headers["Authorization"];

                //string[] value = token.Split("QCMkJV4mKg");
                //string key = value[1];
                string loanid = generalUtility.DecryptPassword(loanSearchRequest.LOAN_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/CustomerAddressDetails?&LOAN_ID=" + loanid + "";
                //CustomerAddressDetailsResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CustomerAddressDetailsResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                //if (nwresponsee.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("CustomerServiceCustomerAddressUpdate")]
        public ActionResult<CustomerAddressUpdateResponse> CustomerAddressUpdate([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                //var token = HttpContext.Request.Headers["Authorization"];

                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/CustomerServiceCustomerAddressUpdate";
                //CustomerAddressUpdateResponse response = generalUtility.InvokePostHttpClient<CustomerAddressUpdateResponse, CustomerAddressUpdateRequest>(UpdateRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                //if (response.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpPost("CustomerAddressUpdateAuthor")]
        public ActionResult<CustomerAddressUpdateAuthorResponse> CustomerAddressUpdateAuthor([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/CustomerAddressUpdateAuthor";
                //var token = HttpContext.Request.Headers["Authorization"];

                //CustomerAddressUpdateAuthorResponse response = generalUtility.InvokePostHttpClient<CustomerAddressUpdateAuthorResponse, CustomerAddressUpdateAuthorRequest>(UpdateRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                //if (response.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(response);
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
                //string token = HttpContext.Request.Headers["Authorization"];

                //string[] value = token.Split("QCMkJV4mKg");
                //string key = value[1];
                string custid = generalUtility.DecryptPassword(getCustomerAddressUpdateRequest.CUST_ID);
                
                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/GetCustomerAddressUpdateDetails?&CUST_ID=" + custid + "";
                //GetCustomerAddressUpdateResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetCustomerAddressUpdateResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                //if (nwresponsee.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


       



        [HttpGet("GetCustomerDetails")]
        public ActionResult<GetCustomerDetailsResponse> GetCustomerDetails([FromQuery]GetCustomerDetailsRequest getCustomerDetailsRequest)
        {
            if (ModelState.IsValid)
            {
                //string token = HttpContext.Request.Headers["Authorization"];

                //string[] value = token.Split("QCMkJV4mKg");
                //string key = value[1];
                string custid = generalUtility.DecryptPassword(getCustomerDetailsRequest.CUST_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/GetCustomerDetails?&CUST_ID=" + custid + "";
                /*GetCustomerDetailsResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetCustomerDetailsResponse>(Uri, null)*/;
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                //if (nwresponsee.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetAllCollateralDetails")]
        public ActionResult<GetAllCollateralDetailsResponse> GetAllCollateralDetails([FromQuery]GetAllCollateralDetailsRequest getAllCollateralDetailsRequest)
        {
            if (ModelState.IsValid)
            {
                //string token = HttpContext.Request.Headers["Authorization"];

                //string[] value = token.Split("QCMkJV4mKg");
                //string key = value[1];
                string loanid = generalUtility.DecryptPassword(getAllCollateralDetailsRequest.LOAN_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/GetAllCollateralDetails?&LOAN_ID=" + loanid + "";
                //GetAllCollateralDetailsResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetAllCollateralDetailsResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                //if (nwresponsee.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }




        [HttpPost("CollateralUpdateMaker")]
        public ActionResult<CollataralUpdateResponse> CollateralUpdateMaker([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {

                string str = Request.inputdata;
               // var token = HttpContext.Request.Headers["Authorization"];
                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/CollateralUpdateMaker";
                //CollataralUpdateResponse response = generalUtility.InvokePostHttpClient<CollataralUpdateResponse, CollataralUpdateRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                //if (response.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("CollateralUpdateAuthor")]
        public ActionResult<CollataralUpdateAuthorResponse> CollateralUpdateAuthor([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
               // var token = HttpContext.Request.Headers["Authorization"];

                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/CollateralUpdateAuthor?";
                //CollataralUpdateAuthorResponse response = generalUtility.InvokePostHttpClient<CollataralUpdateAuthorResponse, CollataralUpdateAuthorRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                //if (response.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(response);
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
                //string token = HttpContext.Request.Headers["Authorization"];

                //string[] value = token.Split("QCMkJV4mKg");
                //string key = value[1];
                string loanid = generalUtility.DecryptPassword(CollateralRequest.LOAN_ID);

                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/GetUpdatedCollateral?LOAN_ID=" + loanid;
                //GetUpdatedCollateralResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetUpdatedCollateralResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                //if (nwresponsee.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpGet("SOALoanDetails")]
        public ActionResult<SOALoanDetailsResponse> SOALoanDetails([FromQuery]SOALoanDetailsRequest Request)
        {
            if (ModelState.IsValid)
            {
                //string token = HttpContext.Request.Headers["Authorization"];

                //string[] value = token.Split("QCMkJV4mKg");
                //string key = value[1];
                string loanid = generalUtility.DecryptPassword(Request.loan_id);
                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/SOALoanDetails?loan_id=" +loanid;
                EncryptedResponse response = generalUtility.EncryptedDtl(Uri);
                //if (response.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpPost("SendEmail")]
        public ActionResult<SendMailResponse> SendEmail([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                //string token = HttpContext.Request.Headers["Authorization"];
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/SendEmail";
                //SendMailResponse response = generalUtility.InvokePostHttpClient<SendMailResponse, SendMailRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                //if (response.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpGet("GetAllStatus")]
        public ActionResult<GetAllStatusResponse> GetAllStatus([FromQuery]GetAllStatusRequest Request)
        {
            if (ModelState.IsValid)
            {
                //string token = HttpContext.Request.Headers["Authorization"];

                //string[] value = token.Split("QCMkJV4mKg");
                //string key = value[1];
                string loanid = generalUtility.DecryptPassword(Request.LOAN_ID);
                string custid = generalUtility.DecryptPassword(Request.CUST_ID);
                string flag = generalUtility.DecryptPassword(Request.flag);

                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/GetAllStatus?LOAN_ID=" + loanid + "&CUST_ID="+custid + "&flag="+ flag + "";
                EncryptedResponse response = generalUtility.EncryptedDtl(Uri);
                //if (response.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(response);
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
                //string token = HttpContext.Request.Headers["Authorization"];

                //string[] value = token.Split("QCMkJV4mKg");
                //string key = value[1];
                string loan_di= generalUtility.DecryptPassword(Request.Loan_Id.ToString());
                string flag = generalUtility.DecryptPassword(Request.Flag.ToString());
                string flag2 = generalUtility.DecryptPassword(Request.Flag2.ToString());
                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/GetInstChargeDetails?Loan_Id=" + loan_di + "&Flag=" + Convert.ToInt32(flag) + "&Flag2="+Convert.ToInt32(flag2) +"";
                EncryptedResponse response = generalUtility.EncryptedDtl(Uri);
                //if (response.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(response);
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
                //string token = HttpContext.Request.Headers["Authorization"];

                //string[] value = token.Split("QCMkJV4mKg");
                //string key = value[1];
                string refno = generalUtility.DecryptPassword(Request.payment_ref_no);

                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/GetPaymentViewerDtl?payment_ref_no="+refno + " ";
                EncryptedResponse response = generalUtility.EncryptedDtl(Uri);
                //if (response.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(response);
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
                //string token = HttpContext.Request.Headers["Authorization"];

                //string[] value = token.Split("QCMkJV4mKg");
                //string key = value[1];
                string fromdate = generalUtility.DecryptPassword(Request.from_date);
                string todate = generalUtility.DecryptPassword(Request.to_date);
                string action = generalUtility.DecryptPassword(Request.action);
                string status = generalUtility.DecryptPassword(Request.COM_BLK_UNBLK_STATUS);

                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/GetBlkUnblkReport?from_date=" + fromdate + "&to_date="+todate+ "&action="+action+ "&COM_BLK_UNBLK_STATUS="+status+"";
                EncryptedResponse response = generalUtility.EncryptedDtl(Uri); return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

         [HttpGet("customdfy")]
        public ActionResult< customerModifyResponse> customdfy([FromQuery]customerModifyRequest Request)
        {
            if (ModelState.IsValid)
            {
                string LOAN_ID = generalUtility.DecryptPassword(Request.LOAN_ID);
                string SRCHMOBILENO = generalUtility.DecryptPassword(Request.SRCHMOBILENO);

                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/customdfy?LOAN_ID=" + LOAN_ID + "&SRCHMOBILENO=" + SRCHMOBILENO + "";
                EncryptedResponse response = generalUtility.EncryptedDtl(Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("customUpdate")]
        public ActionResult<CustomerUpdateingResponce> customUpdate([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/customUpdate";
                //CustomerUpdateingResponce response = generalUtility.InvokeGetHttpClientWithoutRequest<CustomerUpdateingResponce>(Uri, null);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("FirstCutSumpurk")]
        public ActionResult<FirstCutSumparkResponse> FirstCutSumpurk([FromBody]EncryptedRequest request)
        {
            if (ModelState.IsValid)
            {
                string str = request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ServiceDesk/FirstCutSumpurk";
                //CustomerUpdateingResponce response = generalUtility.InvokeGetHttpClientWithoutRequest<CustomerUpdateingResponce>(Uri, null);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);

            }
        }
    }
}
