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
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ExceptionMailController : Controller
    {
        ExceptionMailManager manager = new ExceptionMailManager();
        [HttpGet("ExceptionMail")]
        //public ActionResult<ExceptionMailResponse> Get()
        //{
        //    if (ModelState.IsValid)
        //    {
        //        ExceptionMailResponse mailResponse = manager.SendExceptionsMail();
        //        return Ok(mailResponse);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        [HttpPost("EmailandSMS")]
        public ActionResult<ExceptionMailResponse> Get([FromBody]ExceptionMailRequest Request)
        {
            if (ModelState.IsValid)
            {
               // AssesmentManager assesment = new AssesmentManager();
                return Ok(manager.EmailandSMS(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }


        }

        //[HttpGet("GetProposalIdLostFocus")]
        //public ActionResult<ExceptionMailResponse> Get([FromQuery]ExceptionMailRequest request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        ExceptionMailResponse response = manager.KycDtl1(request);
        //        return Ok(response);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}

    }
}
