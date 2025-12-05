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
    [Route("api/v1/GetDate")]
    [ApiController]
    public class GetDateController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet]
        public ActionResult<GetDateResponse> Get([FromQuery]GetDtRequest getDateRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(getDateRequest.FIRM_ID);
                string branchid = generalUtility.DecryptPassword(getDateRequest.BRANCH_ID);
                string userid = generalUtility.DecryptPassword(getDateRequest.USER_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int branchid1 = Convert.ToInt32(branchid);
                string Uri = appConfiguration.BaseUrlGen + "v1/GetDate?FIRM_ID=" + firmid1 + "&BRANCH_ID=" + branchid1 + "&USER_ID=" + userid + "";
                //GetDateResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetDateResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<GetDateResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/GetDate";
                //GetDateResponse response = generalUtility.InvokePostHttpClient<GetDateResponse, GetDateRequest>(getDateRequest, Uri);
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
