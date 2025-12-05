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
    public class ComplaintRequestController : ControllerBase
    {
        [HttpGet("ServiveRequestType")]
        public ActionResult<SRtypeResponse> ServiveRequestType()
        {
            if (ModelState.IsValid)
            {
                ComplaintRerquestManager ComplaintRerquestManager = new ComplaintRerquestManager();
                return Ok(ComplaintRerquestManager.ServiveRequestType());
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("ServiveSubRequestType")]
        public ActionResult<SRtypeResponse> ServiveSubRequestType([FromBody] SRsubTypeRequest SRsubTypeRequest)
        {
            if (ModelState.IsValid)
            {
                ComplaintRerquestManager ComplaintRerquestManager = new ComplaintRerquestManager();
                return Ok(ComplaintRerquestManager.subreqtype(SRsubTypeRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
        [HttpPost("ComplaintRequestPost")]
        public ActionResult<CRPostResponse> ComplaintRequestPost([FromBody] SRPostRequest request)
        {
            if (ModelState.IsValid)
            {
                ComplaintRerquestManager ComplaintRerquestManager = new ComplaintRerquestManager();
                return Ok(ComplaintRerquestManager.ComplaintRequestPost(request));
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
        [HttpGet("RequestChanelType")]
        public ActionResult<RequestChanelResponse> RequestChanelRequest()
        {
            if (ModelState.IsValid)
            {
                ComplaintRerquestManager ComplaintRerquestManager = new ComplaintRerquestManager();
                return Ok(ComplaintRerquestManager.RequestChaneltype());


            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("RequestClosureType")]
        public ActionResult<RequestClosureResponse> RequestClosureType([FromBody] requestClosureRequest requestClosureRequest)
        {
            if (ModelState.IsValid)
            {
                ComplaintRerquestManager ComplaintRerquestManager = new ComplaintRerquestManager();
                return Ok(ComplaintRerquestManager.closuretype(requestClosureRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
    }
}
