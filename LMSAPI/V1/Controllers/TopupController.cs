using System;
using System.Collections.Generic;
using System.Linq;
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
    [Route("api/v1/Topup")]
    public class TopupController : Controller
    {
        [HttpPost]
        public ActionResult<InstCollectionResponse> Post([FromBody]TopupRequest topupRequest)
        {
            if (ModelState.IsValid)
            {
                InstCollectionManager instCollectionManager = new InstCollectionManager();
                return Ok(instCollectionManager.AddTopUp(topupRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
