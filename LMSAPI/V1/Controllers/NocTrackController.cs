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
    [Route("api/v1/NocTrack")]

    public class NocTrackController : Controller
    {
        [HttpGet("NewTrack")]
        public ActionResult<NocTrackResponse> NewTrack([FromQuery]NocTrackRequest Request)
        {
            if (ModelState.IsValid)
            {
                NocTrackManager TrManager = new NocTrackManager();
                return Ok(TrManager.NocNew(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("PostNewNocTrack")]
        public ActionResult<PostNocResponse> PostNewNocTrack([FromBody]PostNocRequest Request)
        {
            if (ModelState.IsValid)
            {
                NocTrackManager TrManager = new NocTrackManager();
                return Ok(TrManager.PosNocTrack(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
        [HttpGet("GetCustAddress")]
        public ActionResult<NocCustAddressResponse> GetCustAddress([FromQuery]NocCustAddressRequest Request)
        {
            if (ModelState.IsValid)
            {
                NocTrackManager TrManager = new NocTrackManager();
                return Ok(TrManager.NoccustAddress(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}
