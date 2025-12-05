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
    [Route("api/v1/DueDateChange")]
    public class DueDateChangeController : Controller
    {

        [HttpPost("")]
        public ActionResult<DueDateChangeResponse> Post([FromBody]DueDateChangeRequest dueDateChangeRequest)
        {
            if (ModelState.IsValid)
            {
                DueDateChangeManager dueDateChangeManager = new DueDateChangeManager();

                return Ok(dueDateChangeManager.DueDateChange(dueDateChangeRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getEMIDay")]
        public ActionResult<DueDateChangeResponse> Get([FromQuery]EMIDayGetRequest eMIDayGetRequest)
        {
            if (ModelState.IsValid)
            {
                DueDateChangeManager dueDateChangeManager = new DueDateChangeManager();
                return Ok(dueDateChangeManager.GetEMIDay(eMIDayGetRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DueDateChangeGapDays")]
        public ActionResult<DueDateChangeGapDaysResponse> DueDateChangeGapDays([FromBody]DueDateChangeGapDaysRequest dueDateChangeRequest)
        {
            if (ModelState.IsValid)
            {
                DueDateChangeManager dueDateChangeManager = new DueDateChangeManager();

                return Ok(dueDateChangeManager.DueDateChangeGapDays(dueDateChangeRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("DueDateChangeGetApproval")]
        public ActionResult<DueDateChangeGetApprovalResponse> DueDateChangeGetApproval([FromQuery]DueDateChangeGetApprovalRequest eMIDayGetRequest)
        {
            if (ModelState.IsValid)
            {
                DueDateChangeManager dueDateChangeManager = new DueDateChangeManager();
                return Ok(dueDateChangeManager.DueDateChangeGetApproval(eMIDayGetRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DueDateChangePost")]
        public ActionResult<DueDateChangePostResponse> DueDateChangePost([FromBody]DueDateChangePostRequest request)
        {
            if (ModelState.IsValid)
            {
                DueDateChangeManager dueDateChangeManager = new DueDateChangeManager();

                return Ok(dueDateChangeManager.DueDateChangePost(request));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetDueDateChangeCancelRequest")]
        public ActionResult<DueDateChangeGetApprovalResponse> GetDueDateChangeCancelRequest([FromQuery]DueDateChangeGetApprovalRequest eMIDayGetRequest)
        {
            if (ModelState.IsValid)
            {
                DueDateChangeManager dueDateChangeManager = new DueDateChangeManager();
                return Ok(dueDateChangeManager.GetDueDateChangeCancelRequest(eMIDayGetRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetDueDateChangeCancelApproval")]
        public ActionResult<DueDateChangeGetApprovalResponse> GetDueDateChangeCancelApproval([FromQuery]DueDateChangeGetApprovalRequest eMIDayGetRequest)
        {
            if (ModelState.IsValid)
            {
                DueDateChangeManager dueDateChangeManager = new DueDateChangeManager();
                return Ok(dueDateChangeManager.GetDueDateChangeCancelApproval(eMIDayGetRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DueDateChangeGapDaysInterest")]
        public ActionResult<DueDateChangeGapDaysResponse> DueDateChangeGapDaysInterest([FromBody]DueDateChangeGapDaysRequest dueDateChangeRequest)
        {
            if (ModelState.IsValid)
            {
                DueDateChangeManager dueDateChangeManager = new DueDateChangeManager();

                return Ok(dueDateChangeManager.DueDateChangeGapDaysInterest(dueDateChangeRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DueDateChangeGapDaysInterestDate")]
        public ActionResult<DueDateChangeGapDaysInterestResponse> DueDateChangeGapDaysInterestDate([FromBody]DueDateChangeGapDaysRequest dueDateChangeRequest)
        {
            if (ModelState.IsValid)
            {
                DueDateChangeManager dueDateChangeManager = new DueDateChangeManager();

                return Ok(dueDateChangeManager.DueDateChangeGapDaysInterestDate(dueDateChangeRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("BulkDueDateChangePost")]
        public ActionResult<BlkDueDateChangePostResponse> BulkDueDateChangePost([FromBody]BlkDueDateChangePostRequest Request)
        {
            if (ModelState.IsValid)
            {
                DueDateChangeManager dueDateChangeManager = new DueDateChangeManager();

                return Ok(dueDateChangeManager.BulkDueDateChangePost(Request));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("XlcheckDueDateBulkUpload")]
        public ActionResult<xlDueDateBulkUploadResponse> XlcheckDueDateBulkUpload([FromBody]xlDueDateBulkUploadRequest Request)
        {
            if (ModelState.IsValid)
            {
                DueDateChangeManager dueDateChangeManager = new DueDateChangeManager();

                return Ok(dueDateChangeManager.xlcheckDueDateBulkUpload(Request));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }




        [HttpPost("capitalize")]
        public ActionResult<DueDateChangeGapDaysInterestResponse> capitalize([FromBody]DueDateChangeGapDaysRequest dueDateChangeRequest)
        {
            if (ModelState.IsValid)
            {
                DueDateChangeManager dueDateChangeManager = new DueDateChangeManager();

                return Ok(dueDateChangeManager.Capitalize(dueDateChangeRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("chargeseperately")]
        public ActionResult<DueDateChangeGapDaysResponse> chargeseperately([FromBody]DueDateChangeGapDaysRequest dueDateChangeRequest)
        {
            if (ModelState.IsValid)
            {
                DueDateChangeManager dueDateChangeManager = new DueDateChangeManager();

                return Ok(dueDateChangeManager.Chargeseperately(dueDateChangeRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpGet("nointerest")]
        public ActionResult<DueDateChangeGetApprovalResponse> nointerest([FromQuery]DueDateChangeGetApprovalRequest eMIDayGetRequest)
        {
            if (ModelState.IsValid)
            {
                DueDateChangeManager dueDateChangeManager = new DueDateChangeManager();
                return Ok(dueDateChangeManager.GetDueDateChangeCancelRequest(eMIDayGetRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        
    }

}
