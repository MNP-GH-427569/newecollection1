using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using LMSAPIGen.V1.Utilities;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using System;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/CustomerGroup")]
    public class CustomerGroupController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet]
        public ActionResult<CustomerGroupResponse> Get(FirmRequest _firmRequest, string flag)
        {
            if (ModelState.IsValid)
            {
                string flag1 = generalUtility.DecryptPassword(flag);
                string firmid = generalUtility.DecryptPassword(_firmRequest.FIRM_ID);
                int flag2 = Convert.ToInt32(flag1);
                int firmid1 = Convert.ToInt32(firmid);
                string Uri = appConfiguration.BaseUrlGen + "v1/CustomerGroup?flag=" + flag2 + "&FIRM_ID=" + firmid1 + "";
                //CustomerGroupResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CustomerGroupResponse>(Uri, null);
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
