using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class InsuranceAmountController : ControllerBase
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost("InsuranceAmount")]
        public ActionResult<InsuranceAmountResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceAmount/InsuranceAmount";
                //InstrumentRealisationResponse response = generalUtility.InvokePostHttpClient<InstrumentRealisationResponse, InstrumentRealisationRequest>(instrumentRealisationRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("InsurancePayable")]
        public ActionResult<InsurancePayableResponse> InsurancePayable([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceAmount/InsurancePayable";
                //InstrumentRealisationResponse response = generalUtility.InvokePostHttpClient<InstrumentRealisationResponse, InstrumentRealisationRequest>(instrumentRealisationRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("InsuranceDropDown")]
        public ActionResult<InsuranceDropDownResponse> InsuranceDropDown([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceAmount/InsuranceDropDown";
                //InstrumentRealisationResponse response = generalUtility.InvokePostHttpClient<InstrumentRealisationResponse, InstrumentRealisationRequest>(instrumentRealisationRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetInsurancePayable")]

        public ActionResult<GetInsurancePayableResponse> GetInsurancePayable([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceAmount/GetInsurancePayable";
                //InstrumentRealisationResponse response = generalUtility.InvokePostHttpClient<InstrumentRealisationResponse, InstrumentRealisationRequest>(instrumentRealisationRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("DDV")]

        public ActionResult<GDDVResponse> DDV([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceAmount/DDV";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("PaymentReversal")]

        public ActionResult<PaymentReversalResponse> PaymentReversal([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceAmount/PaymentReversal";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("PaymentReversal1")]

        public ActionResult<PaymentReversalResponse> PaymentReversal1([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceAmount/PaymentReversal1";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("DDV1")]

        public ActionResult<GDDVResponse> DDV1([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceAmount/DDV1";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("DDV2")]

        public ActionResult<GDDVResponse> DDV2([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceAmount/DDV2";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("DDV3")]

        public ActionResult<GDDVResponse> DDV3([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceAmount/DDV3";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("PaymentCancelRequest")]
        public ActionResult<PaymentCancelResponse> PaymentCancelRequest([FromBody]EncryptedRequest request)
        {
            if (ModelState.IsValid)
            {
                string str = request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceAmount/PaymentCancelRequest";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("GetPaymentCancelRequest")]
        public ActionResult<GetPaymentCancelResponse> GetPaymentCancelRequest([FromBody]EncryptedRequest request)
        {
            if (ModelState.IsValid)
            {
                string str = request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceAmount/GetPaymentCancelRequest";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpPost("PaymentCancelSearch")]
        public ActionResult<PaymentCancelSearchResponse> PaymentCancelSearch([FromBody]EncryptedRequest request)
        {
            if (ModelState.IsValid)
            {
                string str = request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceAmount/PaymentCancelSearch";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpPost("GetInsurancePayable1")]

        public ActionResult<GetInsurancePayableResponse> GetInsurancePayable1([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceAmount/GetInsurancePayable1";
                //InstrumentRealisationResponse response = generalUtility.InvokePostHttpClient<InstrumentRealisationResponse, InstrumentRealisationRequest>(instrumentRealisationRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("GetPaymentCancelViewer")]
        public ActionResult<GetPaymentCancelResponse> GetPaymentCancelViewer([FromBody]EncryptedRequest request)
        {
            if (ModelState.IsValid)
            {
                string str = request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceAmount/GetPaymentCancelViewer";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("Datewisereport")]
        public ActionResult<DatewisereportResponse> Datewisereport([FromBody]EncryptedRequest request)
        {
            if (ModelState.IsValid)
            {
                string str = request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceAmount/Datewisereport";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("Datewisereport1")]
        public ActionResult<DatewisereportResponse> Datewisereport1([FromBody]EncryptedRequest request)
        {
            if (ModelState.IsValid)
            {
                string str = request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceAmount/Datewisereport1";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("Products")]
        public ActionResult<ProductsResponse> Products([FromBody]EncryptedRequest request)
        {
            if (ModelState.IsValid)
            {
                string str = request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceAmount/Products";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("Bankdetails")]
        public ActionResult<BankdetailsResponse> Bankdetails([FromBody]EncryptedRequest request)
        {
            if (ModelState.IsValid)
            {
                string str = request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceAmount/Bankdetails";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("UtrNumber")]
        public ActionResult<UtrNumberResponse> UtrNumber([FromBody]EncryptedRequest request)
        {
            if (ModelState.IsValid)
            {
                string str = request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Payments/PaymentInfo";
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