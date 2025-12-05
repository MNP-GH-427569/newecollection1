using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Utilities;
using System;

namespace LMSAPIGen.V1.Controllers
{
        [TokenValidator]
        [Route("api/v1/PaymentMode")]
        [ApiController]
        public class PayModeController : Controller
        {
            GeneralUtility generalUtility = new GeneralUtility();
            AppConfiguration appConfiguration = new AppConfiguration();
            EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getPaymentModes")]
            public ActionResult<PaymentModeResponse> Get(string flag, [FromQuery]GeneralRequest generalRequest)
            {
                if (ModelState.IsValid)
                {
                string flag1 = generalUtility.DecryptPassword(flag);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                int flag2 = Convert.ToInt32(flag1);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/PaymentMode/getPaymentModes?flag=" + flag2 + "&FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //PaymentModeResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<PaymentModeResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
                }
                else
                {
                    return BadRequest(ModelState);
                }
            }
        [HttpGet("GetModesOfPayment")]
        public ActionResult<PaymentModeResponse> GetModesOfPayment(string flag, [FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                string flag1 = generalUtility.DecryptPassword(flag);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                int flag2 = Convert.ToInt32(flag1);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/PaymentMode/GetModesOfPayment?flag=" + flag2 + "&FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //PaymentModeResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<PaymentModeResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
            public ActionResult<PaymentModeResponse> Post([FromBody]EncryptedRequest Request)
            {
                if (ModelState.IsValid)
                {
                    string str = Request.inputdata;
                    string Uri = appConfiguration.BaseUrlGen + "v1/PaymentMode";
                  //PaymentModeResponse response = generalUtility.InvokePostHttpClient<PaymentModeResponse, PaymentModeRequest>(paymentModeRequest, Uri);
                   EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                   return Ok(response);
            }
                else
                {
                    return BadRequest(ModelState);
                }
            }
            [HttpPost("UpdatePaymentMode")]
            public ActionResult<PaymentModeResponse> Put([FromBody]EncryptedRequest Request)
            {
                if (ModelState.IsValid)
                {         
                    string str = Request.inputdata;
                    string Uri = appConfiguration.BaseUrlGen + "v1/PaymentMode/UpdatePaymentMode";
                  //PaymentModeResponse response = generalUtility.InvokePostHttpClient<PaymentModeResponse, PaymentModeRequest>(paymentModeRequest, Uri);
                    EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                    return Ok(response);
            }
                else
                {
                    return BadRequest(ModelState);
                }
            }
            [HttpPost("DeletePaymentMode")]
            public ActionResult<PaymentModeResponse> Patch([FromBody]EncryptedRequest Request)
            {
                if (ModelState.IsValid)
                {
                    string str = Request.inputdata;
                    string Uri = appConfiguration.BaseUrlGen + "v1/PaymentMode/DeletePaymentMode";
                   //PaymentModeResponse response = generalUtility.InvokePostHttpClient<PaymentModeResponse, PaymentModeRequest>(paymentModeRequest, Uri);
                    EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                    return Ok(response);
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
                string Uri = appConfiguration.BaseUrlGen + "v1/PaymentMode/GetPayModes";
                //GetPaymentModeResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetPaymentModeResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetSubAccounts")]
        public ActionResult<SubAccountSResponse> GetsubAcc([FromBody]EncryptedRequest Request)
        {

            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/PaymentMode/GetSubAccounts";
                //SubAccountSResponse response = generalUtility.InvokePostHttpClient<SubAccountSResponse, SubAccountRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpGet("adjustschedule")]
        public ActionResult<PaymentModeResponse> adjustschedule(string flag, [FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                string flag1 = generalUtility.DecryptPassword(flag);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                int flag2 = Convert.ToInt32(flag1);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/PaymentMode/adjustschedule?flag=" + flag2 + "&FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //PaymentModeResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<PaymentModeResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }


}
