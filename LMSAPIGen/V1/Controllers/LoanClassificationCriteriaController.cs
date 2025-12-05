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
    [Produces("application/json")]
    [Route("api/v1/LoanClassificationCriteria")]
    public class LoanClassificationCriteriaController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getLoanClassCriteriaData")]
        public ActionResult<LoanClassificationCriteriaResponse> Get([FromQuery]FirmRequest firmRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);
                int firmid1 = Convert.ToInt32(firmid);
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanClassificationCriteria/getLoanClassCriteriaData?FIRM_ID=" + firmid1 + "";
                //LoanClassificationCriteriaResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanClassificationCriteriaResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        //[HttpGet("getLoanClassificationDtls")]
        //public ActionResult<LoanClassificationCriteriaResponse> Get([FromQuery]GeneralRequest generalRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        LoanClassificationCriteriaManager loanClassificationCriteriaManager = new LoanClassificationCriteriaManager();
        //        return Ok(loanClassificationCriteriaManager.GetLoanClassificationDtls(generalRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        [HttpGet("getLoanClassCriteriaDtls")]
        public ActionResult<LoanClassCriteriaDtlRespnse> Get([FromQuery]FirmRequest firmRequest,string loanClassCriteriaID)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);
                string loanclassid = generalUtility.DecryptPassword(loanClassCriteriaID);
                int firmid1 = Convert.ToInt32(firmid);
                int loanclassid1 = Convert.ToInt32(loanclassid);
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanClassificationCriteria/getLoanClassCriteriaDtls?FIRM_ID=" + firmid1 + "&loanClassCriteriaID=" + loanclassid1 + "";
                //LoanClassCriteriaDtlRespnse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanClassCriteriaDtlRespnse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<LoanClassificationCriteriaResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanClassificationCriteria";
                //LoanClassificationCriteriaResponse response = generalUtility.InvokePostHttpClient<LoanClassificationCriteriaResponse, LoanClassificationCriteriaRequest>(loanClassificationCriteriaRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateLoanClassificationCriteria")]
        public ActionResult<LoanClassificationCriteriaResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanClassificationCriteria/UpdateLoanClassificationCriteria";
                //LoanClassificationCriteriaResponse response = generalUtility.InvokePostHttpClient<LoanClassificationCriteriaResponse, LoanClassificationCriteriaRequest>(loanClassificationCriteriaRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteLoanClassificationCriteria")]
        public ActionResult<LoanClassificationCriteriaResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanClassificationCriteria/DeleteLoanClassificationCriteria";
                //LoanClassificationCriteriaResponse response = generalUtility.InvokePostHttpClient<LoanClassificationCriteriaResponse, LoanClassificationCriteriaRequest>(loanClassificationCriteriaRequest, Uri);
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


