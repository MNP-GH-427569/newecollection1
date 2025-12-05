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
    [Route("api/v1/ChargeBulkUpload")]
    public class ChargeBulkUploadController : Controller
    {
        ChargeBulkUploadManager manager = new ChargeBulkUploadManager();
        [HttpPost]
        public ActionResult<ChargeBulkUploadResponse> Post([FromBody]ChargeBulkUploadRequest request)
        {
            if (ModelState.IsValid)
            {
                ChargeBulkUploadResponse Response = manager.ChargeBulkUpload(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("ChargeUploadMakerChecker")]
        public ActionResult<ChargeBulkUploadResponse> ChargeUploadMakerChecker([FromBody]ChargeBulkUploadRequest1 request)
        {
            if (ModelState.IsValid)
            {
                ChargeBulkUploadResponse Response = manager.ChargeUploadMakerChecker(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetUploadeddata")]
        public ActionResult<GetUploadeddataResponse> GetUploadeddata([FromBody]GetUploadeddataRequest request)
        {
            if (ModelState.IsValid)
            {
                GetUploadeddataResponse Response = manager.GetUploadeddata(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }




        [HttpPost("ChargeUploadMakerChecker1")]
        public ActionResult<ChargeBulkUploadResponse1> ChargeUploadMakerChecker1([FromBody]ChargeBulkUploadRequest2 request)
        {
            if (ModelState.IsValid)
            {
                ChargeBulkUploadResponse1 Response = manager.ChargeUploadMakerChecker1(request);
                return Ok(Response);
                /* ChargeBulkUploadManager chargebulkupload1 = new ChargeBulkUploadManager();
                 return Ok(chargebulkupload1.ChargeUploadMakerChecker1(Request));*/
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
