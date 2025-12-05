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
    [Route("api/v1/NocRecieve")]
    public class NocRecieveController : Controller

    {
        [HttpGet("GetLoanDetails")]
        public ActionResult<NocRecieveResponse> GetLoanDetails([FromQuery]NocRecieveRequest Request)
        {
            if (ModelState.IsValid)
            {
                NocRecieveManager RecieveManager = new NocRecieveManager();
                return Ok(RecieveManager.NocRec(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("PostRecieveDetails")]
        public ActionResult<PostRecieveResponse> PostRecieveDetails([FromBody]PostRecieveRequest Request)
        {
            if (ModelState.IsValid)
            {
                NocRecieveManager RecieveManager = new NocRecieveManager();
                return Ok(RecieveManager.PostRec(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }

}
