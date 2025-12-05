using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LMSAPI.V1.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class InsuranceAmountController : ControllerBase
    {
        InsuranceAmountManager insuranceamountManager = new InsuranceAmountManager();

        [HttpPost("InsuranceAmount")]

        public ActionResult<InsuranceAmountResponse> InsuranceAmount([FromBody]InsuranceAmountRequest request)
        {
            if (ModelState.IsValid)
            {
                InsuranceAmountResponse Response = insuranceamountManager.InsuranceAmount(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("InsurancePayable")]

        public ActionResult<InsurancePayableResponse> InsurancePayable([FromBody]InsurancePayableRequest request)
        {
            if (ModelState.IsValid)
            {
                InsurancePayableResponse Response = insuranceamountManager.InsurancePayable(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("InsuranceDropDown")]

        public ActionResult<InsuranceDropDownResponse> InsuranceDropDown([FromBody]InsuranceDropDownRequest request)
        {
            if (ModelState.IsValid)
            {
                InsuranceDropDownResponse Response = insuranceamountManager.InsuranceDropDown(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("GetInsurancePayable")]

        public ActionResult<GetInsurancePayableResponse> GetInsurancePayable([FromBody]GetInsurancePayableRequest request)
        {
            if (ModelState.IsValid)
            {
                GetInsurancePayableResponse Response = insuranceamountManager.GetInsurancePayable(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("DDV")]

        public ActionResult<GDDVResponse> DDV([FromBody]DDVRequest request)
        {
            if (ModelState.IsValid)
            {
                GDDVResponse Response = insuranceamountManager.DDV(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("PaymentReversal")]

        public ActionResult<PaymentReversalResponse> PaymentReversal([FromBody]PaymentReversalRequest request)
        {
            if (ModelState.IsValid)
            {
                PaymentReversalResponse Response = insuranceamountManager.PaymentReversal(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("PaymentReversal1")]

        public ActionResult<PaymentReversalResponse> PaymentReversal1([FromBody]PaymentReversalRequest1 request)
        {
            if (ModelState.IsValid)
            {
                PaymentReversalResponse Response = insuranceamountManager.PaymentReversal1(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("DDV1")]

        public ActionResult<GDDVResponse> DDV1([FromBody]DDV1Request request)
        {
            if (ModelState.IsValid)
            {
                GDDVResponse Response = insuranceamountManager.DDV1(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("DDV2")]

        public ActionResult<GDDVResponse> DDV2([FromBody]DDV2Request request)
        {
            if (ModelState.IsValid)
            {
                GDDVResponse Response = insuranceamountManager.DDV2(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("DDV3")]

        public ActionResult<GDDVResponse> DDV3([FromBody]DDV3Request request)
        {
            if (ModelState.IsValid)
            {
                GDDVResponse Response = insuranceamountManager.DDV3(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("PaymentCancelRequest")]
        public ActionResult<PaymentCancelResponse> PaymentCancelRequest([FromBody]PaymentCancelRequest request)
        {
            if (ModelState.IsValid)
            {
                PaymentCancelResponse Response = insuranceamountManager.PaymentCancelRequest(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpPost("GetPaymentCancelRequest")]
        public ActionResult<GetPaymentCancelResponse> GetPaymentCancelRequest([FromBody]GetPaymentCancelRequest request)
        {
            if (ModelState.IsValid)
            {
                GetPaymentCancelResponse Response = insuranceamountManager.GetPaymentCancelRequest(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("PaymentCancelSearch")]
        public ActionResult<PaymentCancelSearchResponse> PaymentCancelSearch([FromBody]PaymentCancelSearchRequest request)
        {
            if (ModelState.IsValid)
            {
                PaymentCancelSearchResponse Response = insuranceamountManager.PaymentCancelSearch(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("GetInsurancePayable1")]

        public ActionResult<GetInsurancePayableResponse> GetInsurancePayable1([FromBody]GetInsurancePayableRequest request)
        {
            if (ModelState.IsValid)
            {
                GetInsurancePayableResponse Response = insuranceamountManager.GetInsurancePayable1(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpPost("PaymentCancelReason")]

        public ActionResult<PaymentCancelReasonResponse> PaymentCancelReason([FromBody]PaymentCancelReasonRequest request)
        {
            if (ModelState.IsValid)
            {
                PaymentCancelReasonResponse Response = insuranceamountManager.PaymentCancelReason(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("GetPaymentCancelViewer")]
        public ActionResult<GetPaymentCancelResponse> GetPaymentCancelViewer([FromBody]GetPaymentCancelRequest request)
        {
            if (ModelState.IsValid)
            {
                GetPaymentCancelResponse Response = insuranceamountManager.GetPaymentCancelViewer(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("Datewisereport")]
        public ActionResult<DatewisereportResponse> Datewisereport([FromBody]DatewisereportRequest request)
        {
            if (ModelState.IsValid)
            {
                DatewisereportResponse Response = insuranceamountManager.Datewisereport(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("Datewisereport1")]
        public ActionResult<DatewisereportResponse> Datewisereport1([FromBody]DatewisereportRequest request)
        {
            if (ModelState.IsValid)
            {
                DatewisereportResponse Response = insuranceamountManager.Datewisereport1(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("Products")]
        public ActionResult<ProductsResponse> Products([FromBody]ProductsRequest request)
        {
            if (ModelState.IsValid)
            {
                ProductsResponse Response = insuranceamountManager.Products(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("Bankdetails")]
        public ActionResult<BankdetailsResponse> Bankdetails([FromBody]BankdetailsRequest request)
        {
            if (ModelState.IsValid)
            {
                BankdetailsResponse Response = insuranceamountManager.Bankdetails(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}