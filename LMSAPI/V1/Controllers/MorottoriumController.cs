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
    [Route("api/v1/MorottoriumApproval")]
    public class MorottoriumController : Controller
    {
        [HttpGet("getMorottoriumData")]
        public ActionResult<MorottoriumResponse> Get(int _branchID, int _firmID)
        {
            if (ModelState.IsValid)
            {
                MorottoriumManager morottoriumManager = new MorottoriumManager();
                return Ok(morottoriumManager.GetMorottoriumData(_branchID, _firmID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getBranchData")]
        public ActionResult<BranchMasterResponse> Get([FromQuery]FirmRequest _firmRequest)
        {
            if (ModelState.IsValid)
            {
                MorottoriumManager morottoriumManager = new MorottoriumManager();
                return Ok(morottoriumManager.GetBranchData(_firmRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GetMoratoriumRequest")]
        public ActionResult<LoanOutstandingResponse> GetMoratoriumRequest([FromQuery] MorotoriumRequest request)
        {
            if (ModelState.IsValid)
            {
                MorottoriumManager morottoriumManager = new MorottoriumManager();
                return Ok(morottoriumManager.MoratoriumRequest(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("AdMorottorium")]
        public ActionResult<MorottoriumPostResponse> AdMorottorium([FromBody] MorottoriumPostRequest morottoriumPostRequest)
        {
            if (ModelState.IsValid)
            {

                MorottoriumManager morottoriumManager = new MorottoriumManager();
                return Ok(morottoriumManager.AdMorottorium(morottoriumPostRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("getMorottoriumDetails")]
        public ActionResult<MorottoriumGetResponse> GetMorottoriumDetails([FromBody] MorottoriumGetRequest morottoriumDataRequest)
        {
            if (ModelState.IsValid)
            {
                MorottoriumManager morottoriumManager = new MorottoriumManager();
                return Ok(morottoriumManager.GetMorottoriumDetails(morottoriumDataRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("SaveMorottorium")]
        public ActionResult<MorottoriumPostResponse> SaveMorottorium([FromBody] MorottoriumSaveRequest morottoriumSaveRequest)
        {
            if (ModelState.IsValid)
            {

                MorottoriumManager morottoriumManager = new MorottoriumManager();
                return Ok(morottoriumManager.SaveMorottorium(morottoriumSaveRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getMorottoriumDataforEntry")]
        public ActionResult<getMorottoriumDataforEntryResponse> getMorottoriumDataforEntry([FromQuery] getMorottoriumDataforEntryRequest morottoriumDataRequest)
        {
            if (ModelState.IsValid)
            {
                MorottoriumManager morottoriumManager = new MorottoriumManager();
                return Ok(morottoriumManager.getMorottoriumDataforEntry(morottoriumDataRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getMorottoriumDataforApproval")]
        public ActionResult<getMorottoriumDataforApprovalResponse> getMorottoriumDataforApproval([FromQuery] getMorottoriumDataforEntryRequest morottoriumDataRequest)
        {
            if (ModelState.IsValid)
            {
                MorottoriumManager morottoriumManager = new MorottoriumManager();
                return Ok(morottoriumManager.getMorottoriumDataforApproval(morottoriumDataRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("PostMorottoriumApproval")]
        public ActionResult<MorottoriumPostResponse> PostMorottoriumApproval([FromBody] PostMorottoriumApprovalRequest morottoriumSaveRequest)
        {
            if (ModelState.IsValid)
            {

                MorottoriumManager morottoriumManager = new MorottoriumManager();
                return Ok(morottoriumManager.PostMorottoriumApproval(morottoriumSaveRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getMorottoriumCancelDataforRequest")]
        public ActionResult<getMorottoriumDataforApprovalResponse> getMorottoriumCancelDataforRequest([FromQuery] getMorottoriumDataforEntryRequest morottoriumDataRequest)
        {
            if (ModelState.IsValid)
            {
                MorottoriumManager morottoriumManager = new MorottoriumManager();
                return Ok(morottoriumManager.getMorottoriumCancelDataforRequest(morottoriumDataRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getMorottoriumCancelDataforApproval")]
        public ActionResult<getMorottoriumDataforApprovalResponse> getMorottoriumCancelDataforApproval([FromQuery] getMorottoriumDataforEntryRequest morottoriumDataRequest)
        {
            if (ModelState.IsValid)
            {
                MorottoriumManager morottoriumManager = new MorottoriumManager();
                return Ok(morottoriumManager.getMorottoriumCancelDataforApproval(morottoriumDataRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}
