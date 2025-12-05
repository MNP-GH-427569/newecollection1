using APIBaseClassLibrary.V1.Controllers;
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
    [Route("api/v1/WLGeneralParameter")]
    public class WLGeneralParameterController : BaseController
    {
        WLGeneralParameterManager manager = new WLGeneralParameterManager();
        [HttpGet]
        public ActionResult<WLGeneralParameterResponse> Get()
        {
            if (ModelState.IsValid)
            {
                return Ok(manager.Getdata());
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost]
        public ActionResult<WLDataResponse> Getdtl([FromBody]WLDataRequest request)
        {
            if (ModelState.IsValid)
            {
                return Ok(manager.GetDtl(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}

