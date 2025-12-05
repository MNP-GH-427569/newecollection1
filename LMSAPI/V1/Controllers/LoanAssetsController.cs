using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/LoanAssets")]
    public class LoanAssetsController : Controller
    {
        LoanAssetsManager loanAssetsManager = new LoanAssetsManager();
        [HttpGet("GetVehicleDetails")]
        public ActionResult<LoanAssetVehicleDataResponse> GetLoanAssetVehicleDetsils(int optionId, string searchValue, int flag)
        {
            if (ModelState.IsValid)
            {
                return Ok(loanAssetsManager.GetLoanAssetVehicleDetsils(optionId, searchValue, flag));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
