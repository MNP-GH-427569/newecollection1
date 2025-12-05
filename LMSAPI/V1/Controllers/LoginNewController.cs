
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
    [Route("api/v1/LoginNew")]
    public class LoginNewController : Controller
    {
        // GET api/login
        [HttpPost]
        public ActionResult<LoginResponse> Post([FromBody] LoginRequest userLogin)
        {
            if (ModelState.IsValid)
            {
                LoginBLL login = new LoginBLL();
                return Ok(login.userLoginNew(userLogin));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}