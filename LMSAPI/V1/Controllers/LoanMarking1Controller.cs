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
    [Route("api/v1/LoanMarking1")]
    public class LoanMarking1Controller : Controller
    {
        LoanMarking1Manager Manager = new LoanMarking1Manager();

        [HttpPost("GetAssetDetails1")]
        public ActionResult<AssetDetailResponse> GetAsset1([FromBody]LoanMarkingRequest Request)
        {
            if (ModelState.IsValid)
            {
                AssetDetailResponse objResponse = new AssetDetailResponse();
                objResponse = Manager.GetAssetDtl1(Request);
                return objResponse;
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("AddLoanMarking1")]
        public ActionResult<AddLoanMarkingResponse> Add1([FromBody]AddLoanMarkingRequest Request)
        {
            if (ModelState.IsValid)
            {
                AddLoanMarkingResponse objResponse = new AddLoanMarkingResponse();
                objResponse = Manager.AddLoanMarking1(Request);
                return objResponse;
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetLoanMarking1")]
        public ActionResult<LoanMarkingResponse> Get1([FromBody]LoanMarkingRequest Request)
        {
            if (ModelState.IsValid)
            {
                LoanMarkingResponse objResponse = new LoanMarkingResponse();
                objResponse = Manager.GetLoanMarkingDetails1(Request);
                return objResponse;
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("ApprovalLoanMarking1")]
        public ActionResult<AddLoanMarkingResponse> Update1([FromBody]LoanMarkingApprovalRequest Request)
        {
            if (ModelState.IsValid)
            {
                AddLoanMarkingResponse objResponse = new AddLoanMarkingResponse();
                objResponse = Manager.Approval1(Request);
                return objResponse;
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("UpdateLoanMarking1")]
        public ActionResult<AddLoanMarkingResponse> Update([FromBody]UpdateLoanMarkingRequest Request)
        {
            if (ModelState.IsValid)
            {
                AddLoanMarkingResponse objResponse = new AddLoanMarkingResponse();
                objResponse = Manager.UpdateLoanStatus1(Request);
                return objResponse;
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("RemoveLoanMarking1")]
        public ActionResult<AddLoanMarkingResponse> RemoveApproval1([FromBody]UpdateLoanMarkingRequest Request)
        {
            if (ModelState.IsValid)
            {
                AddLoanMarkingResponse objResponse = new AddLoanMarkingResponse();
                objResponse = Manager.ApproveRemoval1(Request);
                return objResponse;
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GetRepoAgency1")]
        public ActionResult<RepoAgencyResponse> Get()
        {
            if (ModelState.IsValid)
            {
                RepoAgencyResponse objResponse = new RepoAgencyResponse();
                objResponse = Manager.GetAgency1();
                return objResponse;
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
