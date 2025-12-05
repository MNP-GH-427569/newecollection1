using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;
namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/Branches")]
    public class BranchMasterController : Controller
    {
        [HttpGet]
        public ActionResult<BranchMasterResponse> Get([FromQuery]FirmRequest firmRequest, int flag, int stateID)
        {
            if (ModelState.IsValid)
            {
                BranchMasterManager branchMasterManager = new BranchMasterManager();
                return Ok(branchMasterManager.GetBranches(firmRequest, flag, stateID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getBranchData")]
        public ActionResult<BranchMasterResponse> Get([FromQuery]FirmRequest firmRequest, int flag)
        {
            if (ModelState.IsValid)
            {
                BranchMasterManager branchMasterManager = new BranchMasterManager();
                return Ok(branchMasterManager.GetBranchData(firmRequest, flag));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getUserBranchData")]
        public ActionResult<BranchMasterResponse> Get([FromQuery]GeneralRequest generalRequest, string empCode)
        {
            if (ModelState.IsValid)
            {
                BranchMasterManager branchMasterManager = new BranchMasterManager();
                return Ok(branchMasterManager.GetUserBranchData(generalRequest, empCode));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}

