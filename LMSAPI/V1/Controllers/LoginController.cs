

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
    [Route("api/v1/Login")]
    public class LoginController : Controller
    {
        // GET api/login
        [HttpPost]
        public ActionResult<LoginResponse> Post([FromBody] LoginRequest userLogin)
        {
            if (ModelState.IsValid)
            {
                LoginBLL login = new LoginBLL();
                return Ok(login.userLogin(userLogin));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
       

        // DELETE api/login/5
        [HttpPost("DeleteLogin")]
        public ActionResult<LogoutResponse> Delete([FromBody]LogoutRequest logoutRequest)
        {
            LogoutResponse logoutResponse = new LogoutResponse();
            if (ModelState.IsValid)
            {
                LoginBLL login = new LoginBLL();
                return Ok(login.userLogout(logoutRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
    }
}