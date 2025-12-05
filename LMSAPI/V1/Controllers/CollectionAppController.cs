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
    [Route("api/v1/CollectionApp")]
    public class CollectionAppController : Controller
    {
        [HttpGet("GetVehicle3rdPartyDtl")]
        public ActionResult<GetVehicle3rdPartyDtlResponse> GetVehicle3rdPartyDtl([FromQuery]GetVehicle3rdPartyDtlRequest request)
        {
            if (ModelState.IsValid)
            {
                CollectionAppManager collBLL = new CollectionAppManager();

                return Ok(collBLL.GetVehicle3rdPartyDtl(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}
