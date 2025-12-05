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
    [Route("api/v1/LoanApplicantsAdd")]
    [ApiController]
    public class LoanApplicantsAddController : ControllerBase
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet]
        public ActionResult<LoanApplicantsAddResponse> Get([FromQuery]LoanDetailsRequest loanaddRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(loanaddRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(loanaddRequest.Product_ID);
                string applicationid = generalUtility.DecryptPassword(loanaddRequest.APPLICATION_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int applicationid1 = Convert.ToInt32(applicationid);
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanApplicantsAdd?FIRM_ID=" + firmid1 + "&Product_ID=" + productid1 + "&APPLICATION_ID=" + applicationid1 + "";
                //LoanApplicantsAddResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanApplicantsAddResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<LoanApplicantsAddResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanApplicantsAdd";
                //LoanApplicantsAddResponse response = generalUtility.InvokePostHttpClient<LoanApplicantsAddResponse, LoanApplicantsAddRequest>(loanRequest, Uri);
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