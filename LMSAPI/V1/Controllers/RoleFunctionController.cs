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
    [Route("api/v1/RoleMenuMapping")]
    public class RoleFunctionController : Controller
    {
        [HttpGet("getRoleFunctions")]
        public ActionResult<RoleFunctionResponse> Get(GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                RoleFunctionManager roleFunctionManager = new RoleFunctionManager();
                return Ok(roleFunctionManager.GetRoleFunctions(generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getMenuDetails")]
        public ActionResult<RoleFunctionResponse> Get(int role_id, GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                RoleFunctionManager roleFunctionManager = new RoleFunctionManager();
                return Ok(roleFunctionManager.GetMenuDetails(role_id, generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<RoleFunctionResponse> Post([FromBody]RoleFunctionRequest roleFunctionRequest)
        {
            if (ModelState.IsValid)
            {
                RoleFunctionManager roleFunctionManager = new RoleFunctionManager();
                return Ok(roleFunctionManager.AddRoleFunctions(roleFunctionRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateRoleMenuMapping")]
        public ActionResult<RoleFunctionResponse> Put([FromBody]RoleFunctionRequest roleFunctionRequest)
        {
            if (ModelState.IsValid)
            {
                RoleFunctionManager roleFunctionManager = new RoleFunctionManager();
                return Ok(roleFunctionManager.UpdateRoleFunctions(roleFunctionRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteRoleMenuMapping")]
        public ActionResult<RoleFunctionResponse> Patch([FromBody]RoleFunctionRequest roleFunctionRequest)
        {
            if (ModelState.IsValid)
            {
                RoleFunctionManager roleFunctionManager = new RoleFunctionManager();
                return Ok(roleFunctionManager.DeleteRoleFunctions(roleFunctionRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getTabDetails")]
        public ActionResult<RoleFunctionResponse> GetTabDetails(TabControlRequest Request)
        {
            if (ModelState.IsValid)
            {
                RoleFunctionManager roleFunctionManager = new RoleFunctionManager();
                return Ok(roleFunctionManager.GetTabDetails(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getReportSectionDetails")]
        public ActionResult<RoleFunctionResponse> GetReportSectionDetails(ReportSectionRequest Request)
        {
            if (ModelState.IsValid)
            {
                RoleFunctionManager roleFunctionManager = new RoleFunctionManager();
                return Ok(roleFunctionManager.GetReportSectionDetails(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
