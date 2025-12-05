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
    [Produces("application/json")]
    [Route("api/v1/InstrumentRealisation")]
    public class InstrumentRealisationController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getPendingClearanceList")]
        public ActionResult<InstrumentRealisationResponse> Get([FromQuery]PendingClearanceRequest pendingClearanceRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(pendingClearanceRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(pendingClearanceRequest.Product_ID);
                string loanid = generalUtility.DecryptPassword(pendingClearanceRequest.LOAN_ID);
                string receiptdate = generalUtility.DecryptPassword(pendingClearanceRequest.RECEIPT_DATE);
                string paymodeid = generalUtility.DecryptPassword(pendingClearanceRequest.PAYMENT_MODE_ID);
                string searchtype = generalUtility.DecryptPassword(pendingClearanceRequest.SEARCH_TYPE);
                string searchdata = generalUtility.DecryptPassword(pendingClearanceRequest.SEARCH_DATA);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                DateTime receiptdate1 = Convert.ToDateTime(receiptdate);
                int paymodeid1 = Convert.ToInt32(paymodeid);
                string Uri = appConfiguration.BaseUrlGen + "v1/InstrumentRealisation/getPendingClearanceList?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "&LOAN_ID=" + loanid + "&RECEIPT_DATE=" + receiptdate1 + "&PAYMENT_MODE_ID="+ paymodeid1 + "&SEARCH_TYPE=" + searchtype + "&SEARCH_DATA=" + searchdata + "";
                //InstrumentRealisationResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<InstrumentRealisationResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }     
        [HttpPost]
        public ActionResult<InstrumentRealisationResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InstrumentRealisation";
                //InstrumentRealisationResponse response = generalUtility.InvokePostHttpClient<InstrumentRealisationResponse, InstrumentRealisationRequest>(instrumentRealisationRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("BulkRealisation")]
        public ActionResult<BulkRealisationResponse> Bulk([FromBody]InstrumentBulkRealisationRequest instrumentRealisationRequest)
        {

            if (ModelState.IsValid)
            {
                //string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InstrumentRealisation/BulkRealisation";
                BulkRealisationResponse response = generalUtility.InvokePostHttpClient<BulkRealisationResponse, InstrumentBulkRealisationRequest>(instrumentRealisationRequest, Uri);
                //EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
