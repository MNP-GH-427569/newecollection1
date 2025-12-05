using LMSAPI.V1.Models.Response;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/LoanAssets")]
    public class LoanAssetsController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();

        [HttpGet("GetVehicleDetails")]
        public ActionResult<LoanAssetVehicleDataResponse> GetLoanAssetVehicleDetsils([FromQuery] string optionId, string searchValue, string flag)
        {
            if (ModelState.IsValid)
            {
                string optionId1 = generalUtility.DecryptPassword(optionId);
                string searchValue1 = generalUtility.DecryptPassword(searchValue);
                string flag1 = generalUtility.DecryptPassword(flag);
                int optionId2 = Convert.ToInt32(optionId1);
                int flag2 = Convert.ToInt32(flag1);
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanAssets/GetVehicleDetails?optionId=" + optionId2 + "&searchValue=" + searchValue1 + "&flag=" + flag2 + "";
                //LoanAssetVehicleDataResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanAssetVehicleDataResponse>(Uri, null);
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
