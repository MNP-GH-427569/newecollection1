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
    [Produces("application/json")]
    [Route("api/v1/ChargeBulkUpload")]
    public class ChargeBulkUploadController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost]
        public ActionResult<ChargeBulkUploadResponse> Post([FromBody]ChargeBulkUploadRequest Request)
        {
            if (ModelState.IsValid)
            {
               // string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ChargeBulkUpload";
                ChargeBulkUploadResponse response = generalUtility.InvokePostHttpClient<ChargeBulkUploadResponse, ChargeBulkUploadRequest>(Request, Uri);
                return Ok(response);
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
                string Uri = appConfiguration.BaseUrlGen + "v1/ChargeBulkUpload/ChargeUploadMakerChecker";
                ChargeBulkUploadResponse response = generalUtility.InvokePostHttpClient<ChargeBulkUploadResponse, ChargeBulkUploadRequest1>(request, Uri);
                return Ok(response);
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
                string Uri = appConfiguration.BaseUrlGen + "v1/ChargeBulkUpload/GetUploadeddata";
                GetUploadeddataResponse response = generalUtility.InvokePostHttpClient<GetUploadeddataResponse, GetUploadeddataRequest>(request, Uri);
                return Ok(response);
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
                string Uri = appConfiguration.BaseUrlGen + "v1/ChargeBulkUpload/ChargeUploadMakerChecker1";
                ChargeBulkUploadResponse1 response = generalUtility.InvokePostHttpClient<ChargeBulkUploadResponse1, ChargeBulkUploadRequest2>(request, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}
