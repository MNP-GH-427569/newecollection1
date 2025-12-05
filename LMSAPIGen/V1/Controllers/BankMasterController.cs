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
    [Route("api/v1/Bank")]
    [ApiController]
    public class BankMasterController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpGet("getBankData")]
        public ActionResult<BankMasterResponse> Get([FromQuery]FirmRequest firmRequest, string flag)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);
                string flag1 = generalUtility.DecryptPassword(flag);
                string Uri = appConfiguration.BaseUrlGen + "v1/Bank/getBankData?FIRM_ID=" + Convert.ToInt32(firmid) + "&flag=" + Convert.ToInt32(flag1) + "";
                //BankMasterResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<BankMasterResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);

                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getBankBranchData")]
        public ActionResult<BankMasterResponse> Get(string bankID)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string bankID1 = generalUtility.DecryptPassword(bankID);
                string Uri = appConfiguration.BaseUrlGen + "v1/Bank/getBankBranchData?bankID=" + Convert.ToInt32(bankID1) + "";
                //BankMasterResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<BankMasterResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getBankDetails")]
        public ActionResult<BankMasterResponse> Get1(string ifscCode)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string ifscCode1 = generalUtility.DecryptPassword(ifscCode);
                string Uri = appConfiguration.BaseUrlGen + "v1/Bank/getBankDetails?ifscCode=" + ifscCode1 + "";
                //BankMasterResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<BankMasterResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<BankMasterResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Bank";
                //BankMasterResponse response = generalUtility.InvokePostHttpClient<BankMasterResponse, BankMasterRequest>(bankMasterRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateBank")]
        public ActionResult<BankMasterResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Bank/UpdateBank";
                //BankMasterResponse response = generalUtility.InvokePostHttpClient<BankMasterResponse, BankMasterRequest>(bankMasterRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteBank")]
        public ActionResult<BankMasterResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Bank/DeleteBank";
                //BankMasterResponse response = generalUtility.InvokePostHttpClient<BankMasterResponse, BankMasterRequest>(bankMasterRequest, Uri);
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
