using ECOLLECTION.V1.BLL;
using ECOLLECTION.V1.Models.Request;
using ECOLLECTION.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ECOLLECTION.V1.Controllers
{


    [Produces("application/json")]
    [Route("api/v1/ECollection")]
    public class LoginCollectionController : Controller
    {
        [HttpPost("LoginCollection")]
        public ActionResult<LoginCollectionResponse> Post([FromBody] LoginCollectionRequest userLogin)
        {
            if (ModelState.IsValid)
            {
                LoginCollectionResponse rsp = new LoginCollectionResponse();
                LoginCollectionManager logincollection = new LoginCollectionManager();
                rsp = logincollection.userLogin(userLogin);
                if (rsp.status.message == "Forbidden")
                {
                    return StatusCode(403, rsp);

                }
                else
                {
                    return Ok(rsp);
                }




            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}

