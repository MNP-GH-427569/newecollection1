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
    [Route("api/v1/ProposalInternalScore")]
    public class ProposalInternalScoreController : Controller
    {
        ProposalInternalScoreManager scoreManager = new ProposalInternalScoreManager();
        [HttpPost]
        public ActionResult<ProposalInternalScoreResponse> Post([FromBody]ProposalInternalScoreRequest internalScoreRequest)
        {
            if (ModelState.IsValid)
            {
                return Ok(scoreManager.AddInternalScore(internalScoreRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        //[HttpPost]
        //public ActionResult<ProposalInternalScoreResponse> Post([FromBody]ProposalBureauScoreRequest internalScoreRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        return Ok(scoreManager.AddBureauScore(internalScoreRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}

        //[HttpGet]
        //public ActionResult<GetInternalScoreResponse> Get([FromQuery]GetInternalScoreRequest scoreRequest)
        //{
        //    if (ModelState.IsValid)
        //    {

        //        return Ok(scoreManager.GetScore(scoreRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
    }
}
