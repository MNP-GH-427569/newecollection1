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
    [Route("api/v1/CollectionReversalBulkUpload")]
    [ApiController]
    public class CollectionReversalBulkUploadController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpPost]
        //public ActionResult<CollectionReversalBulkUploadResponse> Post([FromBody]CollectionRevBulkUploadRequest request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        string Uri = appConfiguration.BaseUrlGen + "v1/CollectionReversalBulkUpload";
        //        CollectionReversalBulkUploadResponse response = generalUtility.InvokePostHttpClient<CollectionReversalBulkUploadResponse, CollectionRevBulkUploadRequest>(request, Uri);
        //        return Ok(Response);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}

        public ActionResult<CollectionReversalBulkUploadResponse> Post([FromBody]CollectionRevBulkUploadRequest request)
        {
            if (ModelState.IsValid)
            {
                //string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CollectionReversalBulkUpload";
                CollectionReversalBulkUploadResponse response = generalUtility.InvokePostHttpClient<CollectionReversalBulkUploadResponse, CollectionRevBulkUploadRequest>(request, Uri);
                //EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
