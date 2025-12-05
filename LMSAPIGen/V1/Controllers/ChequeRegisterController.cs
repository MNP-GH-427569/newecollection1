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
    [Route("api/v1/ChequeRegister")]
    [ApiController]
    public class ChequeRegisterController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();


        [HttpGet]
        public ActionResult<ChequeRegisterResponse> Get([FromQuery]ChequeRegisterRequest registerRequest)
        {

            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string FirmId1 = generalUtility.DecryptPassword(registerRequest.FirmId);
                string BranchId1 = generalUtility.DecryptPassword(registerRequest.BranchId);
                string RefId1 = generalUtility.DecryptPassword(registerRequest.RefId);
                string Uri = appConfiguration.BaseUrlGen + "v1/ChequeRegister?FirmId=" + Convert.ToInt32(FirmId1) + "&BranchId=" + Convert.ToInt32(BranchId1) + "&RefId=" + RefId1 + "";
                //ChequeRegisterResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ChequeRegisterResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("Updation")]
        public ActionResult<ChequeUpadateResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ChequeRegister/Updation";
                //ChequeUpadateResponse response = generalUtility.InvokePostHttpClient<ChequeUpadateResponse, ChequeUpdateRequest>(updateRequest, Uri);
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
