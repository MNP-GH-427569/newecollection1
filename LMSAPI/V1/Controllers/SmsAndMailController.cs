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
    [Route("api/v1/SmsAndMailController")]
    public class SmsAndMailController:ControllerBase
    {
        [HttpPost("SendSMSAndMail")]
        public ActionResult<SmsAndMailResponse> SendSMSAndMail([FromBody]SmsAndMailRequest Request)
        {
            if (ModelState.IsValid)
            {
                ExceptionMailManager bll = new ExceptionMailManager();
                return Ok(bll.EmailandSMS1(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("AutoSendSMSAndMail")]
        public ActionResult<SmsAndMailResponse> AutoSendSMSAndMail()
        {
            if (ModelState.IsValid)
            {
                ExceptionMailManager bll = new ExceptionMailManager();
                return Ok(bll.AutoSendMailSms());
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("PenalSendSMS")]
        public ActionResult<SmsAndMailResponse> PenalSendSMS([FromBody]SmsAndMailRequest Request)
        {
            if (ModelState.IsValid)
            {
                ExceptionMailManager bll = new ExceptionMailManager();
                return Ok(bll.PenalSendSMS(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("PenalSendSMS_partner")]
        public ActionResult<SmsAndMailResponse> PenalSendSMS_partner([FromBody]SmsAndMailRequest Request)
        {
            if (ModelState.IsValid)
            {
                ExceptionMailManager bll = new ExceptionMailManager();
                return Ok(bll.PenalSendSMS_partner(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
