using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/BureauCheck")]
    public class BureauCheckController : Controller
    {
        BureauCheckmanager bureauManager = new BureauCheckmanager();
        //[HttpPost]
        //public ActionResult<EquifaxResponse> Post([FromBody]EquifaxRequest objRequest)
        //{
        //    if (ModelState.IsValid)
        //    {

        //        return Ok(bureauManager.GetEquifaxColor(objRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        //[HttpPost("GetCibilColour")]
        //public ActionResult<CibilResponse> Post([FromBody]CibilRequest objRequest)
        //{

        //    if (ModelState.IsValid)
        //    {

        //        return Ok(bureauManager.getCibilColor(objRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        [HttpPost("GetBureauColour")]
        public ActionResult<CibilResponse> Post([FromBody]CibilRequest objRequest)
        {

            if (ModelState.IsValid)
            {

                return Ok(bureauManager.GetBureauColor(objRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }

}
