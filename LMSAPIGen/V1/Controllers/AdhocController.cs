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
    [Route("api/v1/Adhoc")]
    [ApiController]
    public class AdhocController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpGet("ChargeDtls")]
        public ActionResult<AdhocChargeResponse> Get([FromQuery]AdhocChargeRequest chargeRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string firm_id = generalUtility.DecryptPassword(chargeRequest.Firm_Id);
                string Status_Id = generalUtility.DecryptPassword(chargeRequest.Status_Id);
                string Product_Id = generalUtility.DecryptPassword(chargeRequest.Product_Id);
                int firm_id1 = Convert.ToInt32(firm_id);
                int Product_Id1 = Convert.ToInt32(Product_Id);
                int Status_Id1 = Convert.ToInt32(Status_Id);


                string Uri = appConfiguration.BaseUrlGen + "v1/Adhoc/ChargeDtls?Firm_Id=" + firm_id1 + "&Status_Id=" + Status_Id1 + "&Product_Id=" + Product_Id1 + "";
                //AdhocChargeResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AdhocChargeResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost]
        public ActionResult<AdhocResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Adhoc";
                //AdhocResponse response = generalUtility.InvokePostHttpClient<AdhocResponse, AdhocRequest>(adhocRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("AddAdhocDetailsmaker")]
        public ActionResult<AdhocResponse> AddAdhocDetailsmaker([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Adhoc/AddAdhocDetailsmaker";
                //AdhocResponse response = generalUtility.InvokePostHttpClient<AdhocResponse, AdhocRequest>(adhocRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetDetails")]
        public ActionResult<GetResponse> GetDetails([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Adhoc/GetDetails";
                //AdhocResponse response = generalUtility.InvokePostHttpClient<AdhocResponse, AdhocRequest>(adhocRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("Approve")]
        public ActionResult<AdhocResponse> Approve([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Adhoc/Approve";
                //AdhocResponse response = generalUtility.InvokePostHttpClient<AdhocResponse, AdhocRequest>(adhocRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("Viewer")]
        public ActionResult<ViewerResponse> Viewer([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Adhoc/Viewer";
                //AdhocResponse response = generalUtility.InvokePostHttpClient<AdhocResponse, AdhocRequest>(adhocRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("casetype")]
        public ActionResult<casetypeResponse> casetype([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Adhoc/casetype";
                //AdhocResponse response = generalUtility.InvokePostHttpClient<AdhocResponse, AdhocRequest>(adhocRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("seizing")]
        public ActionResult<seizingResponse> seizing([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Adhoc/seizing";
                //AdhocResponse response = generalUtility.InvokePostHttpClient<AdhocResponse, AdhocRequest>(adhocRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("legalcharges")]
        public ActionResult<legalchargesResponse> legalcharges([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Adhoc/legalcharges";
                //AdhocResponse response = generalUtility.InvokePostHttpClient<AdhocResponse, AdhocRequest>(adhocRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("Receivablegetdetails")]
        public ActionResult<GetResponse> Receivablegetdetails([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Adhoc/Receivablegetdetails";
                //AdhocResponse response = generalUtility.InvokePostHttpClient<AdhocResponse, AdhocRequest>(adhocRequest, Uri);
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
