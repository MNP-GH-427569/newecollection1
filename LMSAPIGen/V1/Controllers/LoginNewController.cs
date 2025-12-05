
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Utilities;
namespace LMSAPIGen.V1.Controllers
{    
    [Route("api/v1/[controller]")]
    [ApiController]
    public class LoginNewController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();       
        [HttpPost]
        public ActionResult<LoginResponse> Post([FromBody] LoginRequest userLogin)
        {
            if (ModelState.IsValid)
            {               
                string Uri = appConfiguration.BaseUrlGen + "v1/LoginNew";
                LoginResponse response = generalUtility.InvokePostHttpClient<LoginResponse, LoginRequest>(userLogin, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}