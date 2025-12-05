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
    [Route("api/v1/Role")]
    public class RoleController : Controller
    {
        [HttpGet("getRoles")]
        public ActionResult<RoleResponse> Get(int flag, GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                RoleManager roleManager = new RoleManager();
                return Ok(roleManager.GetRoles(flag, generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<RoleResponse> Post([FromBody]RoleRequest roleRequest)
        {
            if (ModelState.IsValid)
            {
                RoleManager roleManager = new RoleManager();
                return Ok(roleManager.AddRoles(roleRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateRole")]
        public ActionResult<RoleResponse> Put([FromBody]RoleRequest roleRequest)
        {
            if (ModelState.IsValid)
            {
                RoleManager roleManager = new RoleManager();
                return Ok(roleManager.UpdateRoles(roleRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteRole")]
        public ActionResult<RoleResponse> Patch([FromBody]RoleRequest roleRequest)
        {
            if (ModelState.IsValid)
            {
                RoleManager roleManager = new RoleManager();
                return Ok(roleManager.DeleteRoles(roleRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }


}
