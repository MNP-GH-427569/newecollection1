using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;

namespace LMSAPI.V1.Controllers
{

    [Produces("application/json")]
    [Route("api/v1/PaymentMode")]
    public class PayModeController : Controller
    {
        [HttpGet("getPaymentModes")]
        public ActionResult<PaymentModeResponse> Get(int flag, [FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                PaymentModeManager paymentModeManager = new PaymentModeManager();
                return Ok(paymentModeManager.GetPaymentModes(flag, generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetModesOfPayment")]
        public ActionResult<PaymentModeResponse> GetModesOfPayment(int flag, [FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                PaymentModeManager paymentModeManager = new PaymentModeManager();
                return Ok(paymentModeManager.GetModesOfPayment(flag, generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<PaymentModeResponse> Post([FromBody]PaymentModeRequest paymentModeRequest)
        {
            if (ModelState.IsValid)
            {
                PaymentModeManager paymentModeManager = new PaymentModeManager();
                return Ok(paymentModeManager.AddPaymentModes(paymentModeRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdatePaymentMode")]
        public ActionResult<PaymentModeResponse> Put([FromBody]PaymentModeRequest paymentModeRequest)
        {
            if (ModelState.IsValid)
            {
                PaymentModeManager paymentModeManager = new PaymentModeManager();
                return Ok(paymentModeManager.UpdatePaymentModes(paymentModeRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeletePaymentMode")]
        public ActionResult<PaymentModeResponse> Patch([FromBody]PaymentModeRequest paymentModeRequest)
        {
            if (ModelState.IsValid)
            {
                PaymentModeManager paymentModeManager = new PaymentModeManager();
                return Ok(paymentModeManager.DeletePaymentModes(paymentModeRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getClearenceModes")]
        public ActionResult<PaymentModeResponse> GetClearence(int flag, [FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                PaymentModeManager paymentModeManager = new PaymentModeManager();
                return Ok(paymentModeManager.GetClearencePayment(flag, generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpGet("GetPayModes")]
        public ActionResult<GetPaymentModeResponse> getpaymentmode()
        {

            if (ModelState.IsValid)
            {
                PaymentModeManager paymentModeManager = new PaymentModeManager();
                GetPaymentModeResponse response = paymentModeManager.GtePaymentMode();
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetSubAccounts")]
        public ActionResult<SubAccountSResponse> GetsubAcc([FromBody]SubAccountRequest request)
        {

            if (ModelState.IsValid)
            {
                PaymentModeManager paymentModeManager = new PaymentModeManager();
                SubAccountSResponse response = paymentModeManager.getSubAccount(request);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }


        }

        //[HttpGet("adjustschedule")]
        //public ActionResult<PaymentModeResponse> adjustschedule(int flag, [FromQuery]GeneralRequest generalRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        PaymentModeManager paymentModeManager = new PaymentModeManager();
        //        return Ok(paymentModeManager.Adjustschedule(flag, generalRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }

        //}
    }
}
