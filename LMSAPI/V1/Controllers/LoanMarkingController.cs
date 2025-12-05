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
    [Route("api/v1/LoanMarking")]
    public class LoanMarkingController : Controller
    {
        LoanMarkingManager Manager = new LoanMarkingManager();

        [HttpPost("AddLoanMarking")]
        public ActionResult<AddLoanMarkingResponse> Add([FromBody]AddLoanMarkingRequest Request)
        {
            if (ModelState.IsValid)
            {
                AddLoanMarkingResponse objResponse = new AddLoanMarkingResponse();
                objResponse = Manager.AddLoanMarking(Request);
                return objResponse;
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("ApprovalLoanMarking")]
        public ActionResult<AddLoanMarkingResponse> Update([FromBody]LoanMarkingApprovalRequest Request)
        {
            if (ModelState.IsValid)
            {
                AddLoanMarkingResponse objResponse = new AddLoanMarkingResponse();
                objResponse = Manager.Approval(Request);
                return objResponse;
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetLoanMarking")]
        public ActionResult<LoanMarkingResponse> Get([FromBody]LoanMarkingRequest Request)
        {
            if (ModelState.IsValid)
            {
                LoanMarkingResponse objResponse = new LoanMarkingResponse();
                objResponse = Manager.GetLoanMarkingDetails(Request);
                return objResponse;
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("UpdateLoanMarking")]
        public ActionResult<AddLoanMarkingResponse> Update([FromBody]UpdateLoanMarkingRequest Request)
        {
            if (ModelState.IsValid)
            {
                AddLoanMarkingResponse objResponse = new AddLoanMarkingResponse();
                objResponse = Manager.UpdateLoanStatus(Request);
                return objResponse;
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("RemoveLoanMarking")]
        public ActionResult<AddLoanMarkingResponse> RemoveApproval([FromBody]UpdateLoanMarkingRequest Request)
        {
            if (ModelState.IsValid)
            {
                AddLoanMarkingResponse objResponse = new AddLoanMarkingResponse();
                objResponse = Manager.ApproveRemoval(Request);
                return objResponse;
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetRepoAgency")]
        public ActionResult<RepoAgencyResponse> Get()
        {
            if (ModelState.IsValid)
            {
                RepoAgencyResponse objResponse = new RepoAgencyResponse();
                objResponse = Manager.GetAgency();
                return objResponse;
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetAssetDetails")]
        public ActionResult<AssetDetailResponse> GetAsset([FromBody]LoanMarkingRequest Request)
        {
            if (ModelState.IsValid)
            {
                AssetDetailResponse objResponse = new AssetDetailResponse();
                objResponse = Manager.GetAssetDtl(Request);
                return objResponse;
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
