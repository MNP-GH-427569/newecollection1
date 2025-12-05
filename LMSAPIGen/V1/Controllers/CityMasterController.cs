using System;
using System.Threading.Tasks;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/City")]
    public class CityMasterController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpGet]
        public ActionResult<CityMasterResponse> Get(string flag, string districtID)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string flag1 = generalUtility.DecryptPassword(flag);
                string districtID1 = generalUtility.DecryptPassword(districtID);
                string Uri = appConfiguration.BaseUrlGen + "v1/City?flag=" + Convert.ToInt32(flag1) + "&districtID=" + Convert.ToInt32(districtID1) + "";
                //CityMasterResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CityMasterResponse>(Uri, null);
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
