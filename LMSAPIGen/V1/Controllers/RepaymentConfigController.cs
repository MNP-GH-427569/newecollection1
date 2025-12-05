using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using System;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/RepaymentConfiguration")]
    public class RepaymentConfigController:Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getRepaymentConfigurationData")]
        public ActionResult<RepaymentConfigResponse> Get(GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/RepaymentConfiguration/getRepaymentConfigurationData?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //RepaymentConfigResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<RepaymentConfigResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }      
        [HttpPost]
        public ActionResult<RepaymentConfigResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/RepaymentConfiguration";
                //RepaymentConfigResponse response = generalUtility.InvokePostHttpClient<RepaymentConfigResponse, RepaymentConfigRequest>(repaymentConfigRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateRepaymentConfiguration")]
        public ActionResult<RepaymentConfigResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/RepaymentConfiguration/UpdateRepaymentConfiguration";
                //RepaymentConfigResponse response = generalUtility.InvokePostHttpClient<RepaymentConfigResponse, RepaymentConfigRequest>(repaymentConfigRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteRepaymentConfiguration")]
        public ActionResult<RepaymentConfigResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/RepaymentConfiguration/DeleteRepaymentConfiguration";
                //RepaymentConfigResponse response = generalUtility.InvokePostHttpClient<RepaymentConfigResponse, RepaymentConfigRequest>(repaymentConfigRequest, Uri);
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
