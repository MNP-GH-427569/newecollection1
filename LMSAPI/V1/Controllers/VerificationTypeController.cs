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
    [Route("api/v1/VerificationType")]
    public class VerificationTypeController : Controller
    {
        [HttpGet]
        public ActionResult<VerificationTypeResponse> Get(int flag, [FromQuery]GeneralRequest generalRequest, int type)
        {
            if (ModelState.IsValid)
            {
                VerificationTypeManager verificationTypeManager = new VerificationTypeManager();
                return Ok(verificationTypeManager.GetVerificationTypeDetails(flag, generalRequest, type));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<VerificationTypeResponse> Post([FromBody]VerificationTypeRequest verificationTypeRequest)
        {
            if (ModelState.IsValid)
            {
                VerificationTypeManager verificationTypeManager = new VerificationTypeManager();
                return Ok(verificationTypeManager.AddVerificationType(verificationTypeRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateVerificationType")]
        public ActionResult<VerificationTypeResponse> Put([FromBody]VerificationTypeRequest verificationTypeRequest)
        {
            if (ModelState.IsValid)
            {
                VerificationTypeManager verificationTypeManager = new VerificationTypeManager();
                return Ok(verificationTypeManager.UpdateVerificationType(verificationTypeRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteVerificationType")]
        public ActionResult<VerificationTypeResponse> Patch([FromBody]VerificationTypeRequest verificationTypeRequest)
        {
            if (ModelState.IsValid)
            {
                VerificationTypeManager verificationTypeManager = new VerificationTypeManager();
                return Ok(verificationTypeManager.DeleteVerificationType(verificationTypeRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
