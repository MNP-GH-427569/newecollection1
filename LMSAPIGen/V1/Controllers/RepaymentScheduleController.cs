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
    [Route("api/v1/RepaymentSchedule")]
    [ApiController]
    public class RepaymentScheduleController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet]
        public ActionResult<RepaymentScheduleResponse> Get([FromQuery]RepaymentScheduleRequest repaymentScheduleRequest)
        {
            if (ModelState.IsValid)
            {
                string loanamt = generalUtility.DecryptPassword(repaymentScheduleRequest.LOAN_AMOUNT);
                string tenure1 = generalUtility.DecryptPassword(repaymentScheduleRequest.TENURE);
                string roi1 = generalUtility.DecryptPassword(repaymentScheduleRequest.ROI);
                string tenuredtls = generalUtility.DecryptPassword(repaymentScheduleRequest.TENURE_DTLS);
                string schemeid = generalUtility.DecryptPassword(repaymentScheduleRequest.SCHEME_ID);
                string intstartdt = generalUtility.DecryptPassword(repaymentScheduleRequest.INTEREST_START_DATE);
                decimal loanamt1 = Convert.ToDecimal(loanamt);
                int tenure2 = Convert.ToInt32(tenure1);
                decimal roi2 = Convert.ToDecimal(roi1);
                int schemeid1 = Convert.ToInt32(schemeid);
                string Uri = appConfiguration.BaseUrlGen + "v1/RepaymentSchedule?LOAN_AMOUNT=" + loanamt1 + "&TENURE=" + tenure2 + "&ROI=" + roi2 + "&TENURE_DTLS=" + tenuredtls + "&SCHEME_ID=" + schemeid1 + "&INTEREST_START_DATE=" + intstartdt + "";
                //RepaymentScheduleResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<RepaymentScheduleResponse>(Uri, null);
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
