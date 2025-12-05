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
    [Route("api/v1/Voucher")]
    public class VoucherUploadController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost]
        public ActionResult<VoucherUploadReqResponse> Post([FromBody]VoucherUploadReqRequest Request)
        {
            if (ModelState.IsValid)
            {
               // string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/VoucherUpload";
                 VoucherUploadReqResponse response = generalUtility.InvokePostHttpClient<VoucherUploadReqResponse, VoucherUploadReqRequest>(Request, Uri);
               // EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}
