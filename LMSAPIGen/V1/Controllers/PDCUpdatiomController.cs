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
    [Produces("application/json")]
    [Route("api/v1/PDCUpdation")]
    public class PDCUpdationController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getInstNoList")]
        public ActionResult<PDCUpdationResponse> Get(string loanID)
        {
            if (ModelState.IsValid)
            {
                string loanID1 = generalUtility.DecryptPassword(loanID);
                string Uri = appConfiguration.BaseUrlGen + "v1/PDCUpdation/getInstNoList?loanID=" + loanID1 + "";
                //PDCUpdationResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<PDCUpdationResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getPDCList")]
        public ActionResult<PDCUpdationResponse> Get(string loanID,string flag, string effectiveDt)
        {
            if (ModelState.IsValid)
            {
                string loanID1 = generalUtility.DecryptPassword(loanID);
                string flag1 = generalUtility.DecryptPassword(flag);
                string effectiveDt1 = generalUtility.DecryptPassword(effectiveDt);
                int flag2 = Convert.ToInt32(flag1);
                string Uri = appConfiguration.BaseUrlGen + "v1/PDCUpdation/getPDCList?loanID=" + loanID1 + "&flag=" + flag2 + "&effectiveDt="+ effectiveDt1;
                //PDCUpdationResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<PDCUpdationResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdatePDCData")]
        public ActionResult<PDCUpdationResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/PDCUpdation/UpdatePDCData";
                //PDCUpdationResponse response = generalUtility.InvokePostHttpClient<PDCUpdationResponse, PDCUpdateRequest>(pDCUpdateRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("AddPDCData")]
        public ActionResult<PDCUpdationResponse> Add([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/PDCUpdation/AddPDCData";
                //PDCUpdationResponse response = generalUtility.InvokePostHttpClient<PDCUpdationResponse, PDCAddRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getPDCByApplication")]
        public ActionResult<PDCUpdationResponse> GetPDC(string applicationID)
        {
            if (ModelState.IsValid)
            {
                string applicationID1 = generalUtility.DecryptPassword(applicationID);
                string Uri = appConfiguration.BaseUrlGen + "v1/PDCUpdation/getPDCByApplication?applicationID=" + applicationID1 + "";
                //PDCUpdationResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<PDCUpdationResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getPreviousApplicationDtl")]
        public ActionResult<PreviousDataResponse> PreviousData(string applicationID)
        {
            if (ModelState.IsValid)
            {
                string applicationID1 = generalUtility.DecryptPassword(applicationID);
                string Uri = appConfiguration.BaseUrlGen + "v1/PDCUpdation/getPreviousApplicationDtl?applicationID=" + applicationID1 + "";
                //PreviousDataResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<PreviousDataResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("UpdateChequeReUse")]
        public ActionResult<ChequeResponse> Post1([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/PDCUpdation/UpdateChequeReUse";
                //ChequeResponse response = generalUtility.InvokePostHttpClient<ChequeResponse, ChequeRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("SwapPDC")]
        public ActionResult<ChequeResponse> update([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/PDCUpdation/SwapPDC";
                //ChequeResponse response = generalUtility.InvokePostHttpClient<ChequeResponse, PDCSwapRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetPDCByStatus")]
        public ActionResult<GetPDCByStatusResponse> getData([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/PDCUpdation/GetPDCByStatus";
                //GetPDCByStatusResponse response = generalUtility.InvokePostHttpClient<GetPDCByStatusResponse, GetPDCByStatusRequest>(Request, Uri);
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
