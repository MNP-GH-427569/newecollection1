using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/LoanClassificationCriteria")]
    public class LoanClassificationCriteriaController : Controller
    {

        [HttpGet("getLoanClassCriteriaData")]
        public ActionResult<LoanClassificationCriteriaResponse> Get([FromQuery]FirmRequest firmRequest)
        {
            if (ModelState.IsValid)
            {
                LoanClassificationCriteriaManager loanClassificationCriteriaManager = new LoanClassificationCriteriaManager();
                return Ok(loanClassificationCriteriaManager.GetLoanClassCriteriaData(firmRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        //[HttpGet("getLoanClassificationDtls")]
        //public ActionResult<LoanClassificationCriteriaResponse> Get([FromQuery]GeneralRequest generalRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        LoanClassificationCriteriaManager loanClassificationCriteriaManager = new LoanClassificationCriteriaManager();
        //        return Ok(loanClassificationCriteriaManager.GetLoanClassificationDtls(generalRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        [HttpGet("getLoanClassCriteriaDtls")]
        public ActionResult<LoanClassCriteriaDtlRespnse> Get([FromQuery]FirmRequest firmRequest, int loanClassCriteriaID)
        {
            if (ModelState.IsValid)
            {
                LoanClassificationCriteriaManager loanClassificationCriteriaManager = new LoanClassificationCriteriaManager();
                return Ok(loanClassificationCriteriaManager.GetLoanClassCriteriaDtls(firmRequest, loanClassCriteriaID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<LoanClassificationCriteriaResponse> Post([FromBody]LoanClassificationCriteriaRequest loanClassificationCriteriaRequest)
        {
            if (ModelState.IsValid)
            {
                LoanClassificationCriteriaManager loanClassificationCriteriaManager = new LoanClassificationCriteriaManager();
                return Ok(loanClassificationCriteriaManager.AddLoanClassificationCriteria(loanClassificationCriteriaRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateLoanClassificationCriteria")]
        public ActionResult<LoanClassificationCriteriaResponse> Put([FromBody]LoanClassificationCriteriaRequest loanClassificationCriteriaRequest)
        {
            if (ModelState.IsValid)
            {
                LoanClassificationCriteriaManager loanClassificationCriteriaManager = new LoanClassificationCriteriaManager();
                return Ok(loanClassificationCriteriaManager.UpdateLoanClassificationCriteria(loanClassificationCriteriaRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteLoanClassificationCriteria")]
        public ActionResult<LoanClassificationCriteriaResponse> Patch([FromBody]LoanClassificationCriteriaRequest loanClassificationCriteriaRequest)
        {
            if (ModelState.IsValid)
            {
                LoanClassificationCriteriaManager loanClassificationCriteriaManager = new LoanClassificationCriteriaManager();
                return Ok(loanClassificationCriteriaManager.DeleteLoanClassificationCriteria(loanClassificationCriteriaRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}


