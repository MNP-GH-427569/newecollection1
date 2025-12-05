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
    [Route("api/v1/IRRCalculator")]
    public class IRRCalculatorController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet]
        public ActionResult<IRRCalculatorResponse> Get([FromQuery]IRRCalculatorRequest iRRCalculatorRequest)
        {
            if (ModelState.IsValid)
            {
                string loanamount = generalUtility.DecryptPassword(iRRCalculatorRequest.LOAN_AMOUNT);
                string totinst = generalUtility.DecryptPassword(iRRCalculatorRequest.TOT_INST);
                string hirecharge = generalUtility.DecryptPassword(iRRCalculatorRequest.HIRE_CHARGE);
                string initpay = generalUtility.DecryptPassword(iRRCalculatorRequest.INIT_PAY);
                string intrate = generalUtility.DecryptPassword(iRRCalculatorRequest.INT_RATE);
                string advinst = generalUtility.DecryptPassword(iRRCalculatorRequest.ADV_INST);
                string insurance1 = generalUtility.DecryptPassword(iRRCalculatorRequest.INSURANCE);
                string instval1 = generalUtility.DecryptPassword(iRRCalculatorRequest.INST_VAL1);
                string instval2 = generalUtility.DecryptPassword(iRRCalculatorRequest.INST_VAL2);
                string instval3 = generalUtility.DecryptPassword(iRRCalculatorRequest.INST_VAL3);
                string instval4 = generalUtility.DecryptPassword(iRRCalculatorRequest.INST_VAL4);
                string instdur1 = generalUtility.DecryptPassword(iRRCalculatorRequest.INST_DUR1);
                string instdur2 = generalUtility.DecryptPassword(iRRCalculatorRequest.INST_DUR2);
                string instdur3 = generalUtility.DecryptPassword(iRRCalculatorRequest.INST_DUR3);
                string instdur4 = generalUtility.DecryptPassword(iRRCalculatorRequest.INST_DUR4);
                string inttype = generalUtility.DecryptPassword(iRRCalculatorRequest.INT_TYPE);
                decimal loanamount1 = Convert.ToDecimal(loanamount);
                int totinst1 = Convert.ToInt32(totinst);
                decimal hirecharge1 = Convert.ToDecimal(hirecharge);
                decimal initpay1 = Convert.ToDecimal(initpay);
                decimal intrate1 = Convert.ToDecimal(intrate);
                int advinst1 = Convert.ToInt32(advinst);
                decimal insurance2 = Convert.ToDecimal(insurance1);
                decimal instval11 = Convert.ToDecimal(instval1);
                decimal instval22 = Convert.ToDecimal(instval2);
                decimal instval33 = Convert.ToDecimal(instval3);
                decimal instval44 = Convert.ToDecimal(instval4);
                int instdur11 = Convert.ToInt32(instdur1);
                int instdur22 = Convert.ToInt32(instdur2);
                int instdur33 = Convert.ToInt32(instdur3);
                int instdur44 = Convert.ToInt32(instdur4);
                int inttype1 = Convert.ToInt32(inttype);
                string Uri = appConfiguration.BaseUrlGen + "v1/IRRCalculator?LOAN_AMOUNT=" + loanamount1 + "&TOT_INST=" + totinst1 + "&HIRE_CHARGE=" + hirecharge1 + "&INIT_PAY=" + initpay1 + "&INT_RATE=" + intrate1 + "&ADV_INST=" + advinst1 + "&INSURANCE=" + insurance2 + "&INST_VAL1=" + instval11 + "&INST_VAL2=" + instval22 + "&INST_VAL3=" + instval33 + "&INST_VAL4=" + instval44 + "&INST_DUR1=" + instdur11 + "&INST_DUR2=" + instdur22 + "&INST_DUR3=" + instdur33 + "&INST_DUR4=" + instdur44 + "&INT_TYPE=" + inttype1 + "";
                //IRRCalculatorResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<IRRCalculatorResponse>(Uri, null);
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
