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
    [Route("api/v1/InstallmentSchedule")]
    [ApiController]
    public class InstallmentScheduleController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet]
        public ActionResult<InstScheduleResponse> Get([FromQuery]EMICalculatorRequest emiCalculatorRequest)
        {
            if (ModelState.IsValid)
            {
                string loanamt = generalUtility.DecryptPassword(emiCalculatorRequest.LOAN_AMOUNT);
                string tenure1 = generalUtility.DecryptPassword(emiCalculatorRequest.TENURE);
                string duration1 = generalUtility.DecryptPassword(emiCalculatorRequest.DURATION);
                string roi1 = generalUtility.DecryptPassword(emiCalculatorRequest.ROI);
                string inttype1 = generalUtility.DecryptPassword(emiCalculatorRequest.INTTYPE);
                string loantype1 = generalUtility.DecryptPassword(emiCalculatorRequest.LOANTYPE);
                string collecttype1 = generalUtility.DecryptPassword(emiCalculatorRequest.COLLECTTYPE);
                decimal loanamt1 = Convert.ToDecimal(loanamt);
                int tenure2 = Convert.ToInt32(tenure1);
                int duration2 = Convert.ToInt32(duration1);
                decimal roi2 = Convert.ToDecimal(roi1);
                int inttype2 = Convert.ToInt32(inttype1);
                int loantype2 = Convert.ToInt32(loantype1);
                int collecttype2 = Convert.ToInt32(collecttype1);
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentSchedule?LOAN_AMOUNT=" + loanamt1 + "&TENURE=" + tenure2 + "&DURATION=" + duration2 + "&ROI=" + roi2 + "&INTTYPE=" + inttype2 + "&LOANTYPE=" + loantype2 + "&COLLECTTYPE=" + collecttype2 + "";
                //InstScheduleResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<InstScheduleResponse>(Uri, null);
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
