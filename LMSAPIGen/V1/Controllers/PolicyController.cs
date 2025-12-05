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
    [Route("api/v1/Policies")]
    [ApiController]
    public class PolicyController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet]
        public ActionResult<PolicyResponse> Get([FromQuery]GeneralRequest generalRequest, string flag)
        {
            if (ModelState.IsValid)
            {
                string flag1 = generalUtility.DecryptPassword(flag);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                int flag2 = Convert.ToInt32(flag1);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/Policies?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "&flag=" + flag2 + "";
                //PolicyResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<PolicyResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getPolicyChkDetails")]
        public ActionResult<PolicyChkResponse> Get([FromQuery]PolicyInputRequest policyInputRequest)
        {
            if (ModelState.IsValid)
            {
                string policyid = generalUtility.DecryptPassword(policyInputRequest.POLICY_ID);
                string inputdtls = generalUtility.DecryptPassword(policyInputRequest.INPUT_DETAILS);
                string productid = generalUtility.DecryptPassword(policyInputRequest.PRODUCT_ID);
                int policyid1 = Convert.ToInt32(policyid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/Policies/getPolicyChkDetails?POLICY_ID=" + policyid1 + "&INPUT_DETAILS=" + inputdtls + "&PRODUCT_ID=" + productid1 + "";
                //PolicyChkResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<PolicyChkResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getPolicyChkDtls")]//TEMPCUST
        public ActionResult<PolicyChkResponse> GetData([FromQuery]PolicyInputRequest policyInputRequest)
        {
            if (ModelState.IsValid)
            {
                string policyid = generalUtility.DecryptPassword(policyInputRequest.POLICY_ID);
                string inputdtls = generalUtility.DecryptPassword(policyInputRequest.INPUT_DETAILS);
                string productid = generalUtility.DecryptPassword(policyInputRequest.PRODUCT_ID);
                int policyid1 = Convert.ToInt32(policyid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/Policies/getPolicyChkDtls?POLICY_ID=" + policyid1 + "&INPUT_DETAILS=" + inputdtls + "&PRODUCT_ID=" + productid1 + "";
                //PolicyChkResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<PolicyChkResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        //[HttpPost]
        //public ActionResult<UserSMSEmailResponse> Post([FromBody]UserSMSEmailRequest userSMSEmailRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        PolicyManager policyManager = new PolicyManager();
        //        return Ok(policyManager.UserSendSMS(userSMSEmailRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
    }
}

