using System;
using System.Threading.Tasks;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/InstrumentReturnReason")]
    public class InstrReturnReasonController:Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getInstrReturnReasonData")]
        public ActionResult<InstrReturnReasonResponse> Get([FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/InstrumentReturnReason/getInstrReturnReasonData?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //InstrReturnReasonResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<InstrReturnReasonResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }      
        [HttpPost]
        public ActionResult<InstrReturnReasonResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InstrumentReturnReason";
                //InstrReturnReasonResponse response = generalUtility.InvokePostHttpClient<InstrReturnReasonResponse, InstrReturnReasonRequest>(instrReturnReasonRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateInstrumentReturnReason")]
        public ActionResult<InstrReturnReasonResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InstrumentReturnReason/UpdateInstrumentReturnReason";
                //InstrReturnReasonResponse response = generalUtility.InvokePostHttpClient<InstrReturnReasonResponse, InstrReturnReasonRequest>(instrReturnReasonRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteInstrumentReturnReason")]
        public ActionResult<InstrReturnReasonResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InstrumentReturnReason/DeleteInstrumentReturnReason";
                //InstrReturnReasonResponse response = generalUtility.InvokePostHttpClient<InstrReturnReasonResponse, InstrReturnReasonRequest>(instrReturnReasonRequest, Uri);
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
