using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Utilities;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/AccrualReport")]
    public class AccrualReportController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpGet]
        public ActionResult<AccrualReportResponse> Get([FromQuery]AccrualReportRequest accrualReportRequest) 
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string valdt = generalUtility.DecryptPassword(accrualReportRequest.VALUE_DT);
                DateTime valdt1 = Convert.ToDateTime(valdt);
                string Uri = appConfiguration.BaseUrlGen + "v1/AccrualReport?VALUE_DT=" + valdt1 + "";
                //AccrualReportResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AccrualReportResponse>(Uri, null);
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
