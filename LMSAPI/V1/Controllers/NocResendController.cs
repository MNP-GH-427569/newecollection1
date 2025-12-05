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
    [Route("api/v1/NocResend")]
    public class NocResendController : Controller
    {
        [HttpGet("GetLoanData")]
        public ActionResult<NocResendResponse> GetLoanData([FromQuery]NocResendRequest Request)
        {
            if (ModelState.IsValid)
            {
                NocResendManager ResendManager = new NocResendManager();
                return Ok(ResendManager.NocResend(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("PostResendDetails")]
        public ActionResult<PostResendResponse> PostResendDetails([FromBody]PostResendRequest Request)
        {
            if (ModelState.IsValid)
            {
                NocResendManager TrManager = new NocResendManager();
                return Ok(TrManager.PostRes(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }




    }
}
