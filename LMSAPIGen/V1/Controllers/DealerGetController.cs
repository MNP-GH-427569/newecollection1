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
    [Route("api/v1/DealerGet")]
    [ApiController]
    public class DealerGetController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet]
        public ActionResult<DealerGetResponse> Get([FromQuery]DealerGetRequest request)
        {
            if (ModelState.IsValid)
            {
                string stateid = generalUtility.DecryptPassword(request.State_id);
                string branchid = generalUtility.DecryptPassword(request.Branch_id);
                string flag1 = generalUtility.DecryptPassword(request.flag);
                int stateid1 = Convert.ToInt32(stateid);
                int branchid1 = Convert.ToInt32(branchid);
                int flag2 = Convert.ToInt32(flag1);
                string Uri = appConfiguration.BaseUrlGen + "v1/DealerGet?State_id=" + stateid1 + "&Branch_id=" + branchid1 + "&flag=" + flag2 + "";
                //DealerGetResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DealerGetResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
