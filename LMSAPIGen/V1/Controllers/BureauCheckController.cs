using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/BureauCheck")]
    public class BureauCheckController : Controller
    {

        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        //[HttpPost]
        //public ActionResult<EquifaxResponse> Post([FromBody]EquifaxRequest objRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        string Uri = appConfiguration.BaseUrlGen + "v1/BureauCheck";
        //        EquifaxResponse response = generalUtility.InvokePostHttpClient<EquifaxResponse, EquifaxRequest>(objRequest, Uri);
        //        return Ok(response);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}

        //[HttpPost("GetCibilColour")]
        //public ActionResult<CibilResponse> Post([FromBody]CibilRequest objRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        string Uri = appConfiguration.BaseUrlGen + "v1/BureauCheck/GetCibilColour";
        //        CibilResponse response = generalUtility.InvokePostHttpClient<CibilResponse, CibilRequest>(objRequest, Uri);
        //        return Ok(response);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }

        //}
        [HttpPost("GetBureauColour")]
        public ActionResult<CibilResponse> Post([FromBody]EncryptedRequest Request)
        {

            if (ModelState.IsValid)
            {
                string str = Request.inputdata;

                string Uri = appConfiguration.BaseUrlGen + "v1/BureauCheck/GetBureauColour";
                //CibilResponse response = generalUtility.InvokePostHttpClient<CibilResponse, CibilRequest>(objRequest, Uri);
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
