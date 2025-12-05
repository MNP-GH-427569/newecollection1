using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ComplaintRequestController : ControllerBase
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("ServiveRequestType")]
        public ActionResult<SRtypeResponse> Get()
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/ComplaintRequest/ServiveRequestType";
                //SRtypeResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<SRtypeResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
        [HttpPost("ServiveSubRequestType")]
        public ActionResult<SRsubTypeResponse> ServiveSubRequestType([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ComplaintRequest/ServiveSubRequestType";
                //SRsubTypeResponse response = generalUtility.InvokePostHttpClient<SRsubTypeResponse, SRsubTypeRequest>(SRsubTypeRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("ComplaintRequestPost")]
        public ActionResult<CRPostResponse> ComplaintRequestPost([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ComplaintRequest/ComplaintRequestPost";
                //CRPostResponse response = generalUtility.InvokePostHttpClient<CRPostResponse, SRPostRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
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
                string Uri = appConfiguration.BaseUrlGen + "v1/ComplaintRequest/RequestChaneltype";
                //RequestChanelResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<RequestChanelResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("RequestClosureType")]
        public ActionResult<RequestClosureResponse> RequestClosureType([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ComplaintRequest/RequestClosureType";
                //RequestClosureResponse response = generalUtility.InvokePostHttpClient<RequestClosureResponse, requestClosureRequest>(requestClosureRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
