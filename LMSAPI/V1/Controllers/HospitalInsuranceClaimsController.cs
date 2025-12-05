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
    [Route("api/v1/HospitalInsuranceClaimsController")]
    public class HospitalInsuranceClaimsController : BaseController
    {
        //[HttpPost("InsuranceClaimMakerInsertdata")]
        //public ActionResult<InsuranceinsertResponce> post([FromBody]InsuranceinsertRequest Request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        HospitalInsuranceClaimsManager manager = new HospitalInsuranceClaimsManager();
        //        return Ok(manager.insertData(Request));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        //[HttpPost("InsuranceClaimMakerFetchdata")]
        //public ActionResult<InsuranceClaimsResponse> Post1([FromBody]InsuranceClaimsRequest request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        HospitalInsuranceClaimsManager manager = new HospitalInsuranceClaimsManager();
        //        return Ok(manager.Dropdown(request));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }

        //}
      
       
        //[HttpGet("InsuranceClaimCheckerFetchdata")]
        //public ActionResult<hospialClaimCheckerFetchdataResponse> get([FromQuery]ClaimCheckerFetchdataRequest Request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        HospitalInsuranceClaimsManager manager = new HospitalInsuranceClaimsManager();
        //        return Ok(manager.Fetchdata(Request));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }

        //}
        //[HttpPost("InsuranceClaimCheckerinsertion")]
        //public ActionResult<ClaimCheckerinsertResponse> insert([FromBody]ClaimCheckerinsertRequest Request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        HospitalInsuranceClaimsManager manager = new HospitalInsuranceClaimsManager();
        //        return Ok(manager.insert(Request));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
       
       

    }
}
