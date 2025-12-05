
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;


namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/Adhoc")]
    public class AdhocController : Controller
    {
        AdhocManager adhocManager = new AdhocManager();
        [HttpGet("ChargeDtls")]
        public ActionResult<AdhocChargeResponse> Get([FromQuery]AdhocChargeRequest chargeRequest)
        {
            if (ModelState.IsValid)
            {

                return Ok(adhocManager.GetChargeDetails(chargeRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost]
        public ActionResult<AdhocResponse> Post([FromBody]AdhocRequest adhocRequest)
        {
            if (ModelState.IsValid)
            {
                AdhocResponse adhocResponse = adhocManager.AddAdhocDetails(adhocRequest);
                return Ok(adhocResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("AddAdhocDetailsmaker")]
        public ActionResult<AdhocResponse> AddAdhocDetailsmaker([FromBody]AdhocRequest1 adhocRequest)
        {
            if (ModelState.IsValid)
            {
                AdhocResponse adhocResponse = adhocManager.AddAdhocDetailsmaker(adhocRequest);
                return Ok(adhocResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetDetails")]
        public ActionResult<GetResponse> GetDetails([FromBody]GetRequest getRequest)
        {
            if (ModelState.IsValid)
            {
                GetResponse getResponse = adhocManager.GetDetails(getRequest);
                return Ok(getResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("Approve")]
        public ActionResult<AdhocResponse> Approve([FromBody]ApproveRequest approveRequest)
        {
            if (ModelState.IsValid)
            {
                AdhocResponse adhocResponse = adhocManager.Approve(approveRequest);
                return Ok(adhocResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("Viewer")]
        public ActionResult<ViewerResponse> Viewer([FromBody]ViewerRequest viewerRequest)
        {
            if (ModelState.IsValid)
            {
                ViewerResponse viewerResponse = adhocManager.Viewer(viewerRequest);
                return Ok(viewerResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("casetype")]
        public ActionResult<casetypeResponse> casetype([FromBody]casetypeRequest casetypRequest)
        {
            if (ModelState.IsValid)
            {
                casetypeResponse casetypResponse = adhocManager.Casetype(casetypRequest);
                return Ok(casetypResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("seizing")]
        public ActionResult<seizingResponse> seizing([FromBody]seizingRequest seizRequest)
        {
            if (ModelState.IsValid)
            {
                seizingResponse seizResponse = adhocManager.seizing(seizRequest);
                return Ok(seizResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("legalcharges")]
        public ActionResult<legalchargesResponse> legalcharges([FromBody]legalchargesRequest legalchargeRequest)
        {
            if (ModelState.IsValid)
            {
                legalchargesResponse legalchargeResponse = adhocManager.legalcharges(legalchargeRequest);
                return Ok(legalchargeResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("Receivablegetdetails")]
        public ActionResult<GetResponse> ReceivableApprove([FromBody]GetRequest getRequest)
        {
            if (ModelState.IsValid)
            {
                GetResponse getResponse = adhocManager.Receivablegetdetails(getRequest);
                return Ok(getResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GetChrgDtls")]
        public ActionResult<GetChrgDtlsResponse> GetChrg([FromQuery]GetChrgDtlsRequest chargeRequest)
        {
            if (ModelState.IsValid)
            {

                return Ok(adhocManager.GetChrgDetails(chargeRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }




    }
}
