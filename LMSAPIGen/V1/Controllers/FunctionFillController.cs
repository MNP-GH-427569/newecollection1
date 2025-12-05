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
    [Route("api/v1/FunctionFill")]
    [ApiController]
    public class FunctionFillController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpGet("GetFunctionFill")]
        public ActionResult<NocTrackResponse> Get()
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/FunctionFill/GetFunctionFill";
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
