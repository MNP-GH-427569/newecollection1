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
    [Route("api/v1/InsuranceChargeClearance")]
    public class InsuranceChargeClearanceController: Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost("GetData")]
        public ActionResult<InsuranceChargeClearanceResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceChargeClearance/GetData";
                //InsuranceChargeClearanceResponse response = generalUtility.InvokePostHttpClient<InsuranceChargeClearanceResponse, InsuranceChargeClearanceRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("Add")]
        public ActionResult<InstrumentRealisationResponse> Post1([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceChargeClearance/Add";
                //InstrumentRealisationResponse response = generalUtility.InvokePostHttpClient<InstrumentRealisationResponse, InstrumentRealisationRequest>(instrumentRealisationRequest, Uri);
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
