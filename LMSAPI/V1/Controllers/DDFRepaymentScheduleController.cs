using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/DDFRepaymentSchedule")]
    public class DDFRepaymentScheduleController:Controller
    {

        [HttpGet("getDDFLoanData")]
        public ActionResult<DDFRepaymentResponse> getLoanData([FromQuery]DDFRepaymentRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                DDFRepaymentManager rescheduleManager = new DDFRepaymentManager();
                return Ok(rescheduleManager.getLoanData(loanSearchRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GetDDFRepaymentSchedule")]
        public ActionResult<GetDDFRepaymentScheduleResponse> getDDFRepaymentSchedule([FromQuery]GetDDFRepaymentScheduleRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                DDFRepaymentManager rescheduleManager = new DDFRepaymentManager();
                return Ok(rescheduleManager.GetRepaymentScheduleData(loanSearchRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getDDFAllLoanData")]
        public ActionResult<GetDDFgetAllLoanResponse> getAllLoanData([FromQuery]GetDDFgetAllLoanRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                DDFRepaymentManager rescheduleManager = new DDFRepaymentManager();
                return Ok(rescheduleManager.getAllLoanData(loanSearchRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GetDDFExistingRepayment")]
        public ActionResult<DDFExistingRepaymentResponse> GetDDFExistingRepayment([FromQuery]DDFExistingRepaymentRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                DDFRepaymentManager rescheduleManager = new DDFRepaymentManager();
                return Ok(rescheduleManager.GetDDFExistingRepayment(loanSearchRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("xlcheckBulkUpload")]
        public ActionResult<xlBulkUploadResponse> xlcheckBulkUpload([FromBody]xlBulkUploadRequest uploadRequest)
        {
            if (ModelState.IsValid)
            {
                DDFRepaymentManager rescheduleManager = new DDFRepaymentManager();
                return Ok(rescheduleManager.xlcheckBulkUpload(uploadRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("ddfBulkUpload")]
        public ActionResult<ddfBulkUploadResponse> ddfBulkUpload([FromBody]ddfBulkUploadRequest bulkRequest)
        {
            if (ModelState.IsValid)
            {
                DDFRepaymentManager rescheduleManager = new DDFRepaymentManager();
                return Ok(rescheduleManager.ddfBulkUpload(bulkRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GetDDFdetails")]
        public ActionResult<GetDDFResponse> GetDDFdetails([FromQuery]GetDDFRequest Request)
        {
            if (ModelState.IsValid)
            {
                DDFRepaymentManager rescheduleManager = new DDFRepaymentManager();
                return Ok(rescheduleManager.GetDDFdetails(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}
