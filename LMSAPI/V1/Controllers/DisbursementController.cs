using LMSAPI.V1.BLL;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static LMSAPI.V1.Models.Response.DisbursementResponse;

namespace LMSAPI.V1.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class DisbursementController : ControllerBase
    {
        DisbursementManager disbursementManager = new DisbursementManager();

        //[HttpGet("GetDisbursementPDDFlag")]
        //public ActionResult<DisbursementPDDResponse> Get(int functionID, int firmId, int productID)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        DisbursementPDDResponse disbursementPDDResponse = disbursementManager.GetDisbursementPDDFlag(functionID, firmId, productID);
        //        return Ok(disbursementPDDResponse);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        //[HttpGet("GetDivision")]
        //public ActionResult<GetDivisionResponse> GetDivision(int moduleid)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        GetDivisionResponse divisionResponse = disbursementManager.GetDivision(moduleid);
        //        return Ok(divisionResponse);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
    }
}
