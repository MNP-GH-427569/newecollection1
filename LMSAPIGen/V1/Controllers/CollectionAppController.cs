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
    [Route("api/v1/CollectionApp")]
    public class CollectionAppController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpGet("GetVehicle3rdPartyDtl")]
        public ActionResult<GetVehicle3rdPartyDtlResponse> Get([FromQuery]GetVehicle3rdPartyDtlRequest Request)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string loginid = generalUtility.DecryptPassword(Request.loan_id);
                string Todate = generalUtility.DecryptPassword(Request.to_date);
                string Fromdate = generalUtility.DecryptPassword(Request.from_date);
                string Flag = generalUtility.DecryptPassword(Request.flag);

                string Uri = appConfiguration.BaseUrlGen + "v1/CollectionApp/GetVehicle3rdPartyDtl?loan_id=" + loginid + "&from_date="+ Fromdate+ "&to_date="+ Todate+ "&flag="+ Flag+"";
                //InstallmentDtlResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<InstallmentDtlResponse>(Uri, null);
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
