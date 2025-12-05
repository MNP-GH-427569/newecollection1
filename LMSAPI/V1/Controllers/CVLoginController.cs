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
    [Route("api/v1/CVLogin")]
    public class CVLoginController : Controller
    {
        [HttpPost("UserLogin")]
        public ActionResult<CVLoginResponse> UserLogin([FromBody] CVLoginRequest userLogin)
        {
            if (ModelState.IsValid)
            {
                CVLoginBLL login = new CVLoginBLL();
                return Ok(login.userLogin(userLogin));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetBranchList")]
        public ActionResult<CVLoginBranchResponse> getBranchList([FromBody] CVLoginBranchRequest Request)
        {
            if (ModelState.IsValid)
            {
                CVLoginBLL login = new CVLoginBLL();
                return Ok(login.getBranchList(Request));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
