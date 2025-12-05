using Microsoft.AspNetCore.Mvc;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/KnockOff")]
    public class KnockOffController : Controller
    {
        KnockOffManager Manager = new KnockOffManager();
        [HttpPost("GetLoanDetails")]
        public ActionResult<SearchLoanResponse> Add([FromBody]SearchLoanRequest Request)
        {
            if (ModelState.IsValid)
            {
                SearchLoanResponse objResponse = new SearchLoanResponse();
                objResponse = Manager.GetLoanDetails(Request);
                return objResponse;
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        //[HttpPost("GetLoanAmount")]
        //public ActionResult<KnockOffResponse> Get([FromBody]SearchLoanRequest Request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        KnockOffResponse objResponse = new KnockOffResponse();
        //        objResponse = Manager.GetBalanceDtl(Request);
        //        return objResponse;
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        [HttpPost("GetPayables")]
        public ActionResult<LoanKnockOffPayableResponse> GetPayables([FromBody] LoanNoSearchRequest Request)
        {
            if (ModelState.IsValid)
            {
                LoanKnockOffPayableResponse objResponse = new LoanKnockOffPayableResponse();
                objResponse = Manager.GetPayables(Request);
                return objResponse;
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
      
        [HttpPost("GetReceivables")]
        public ActionResult<LoanKnockOffReceivableResponse> GetReceivables([FromBody] LoanNoSearchRequest Request)
        {
            if (ModelState.IsValid)
            {
                LoanKnockOffReceivableResponse objResponse = new LoanKnockOffReceivableResponse();
                objResponse = Manager.GetReceivables(Request);
                return objResponse;
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetTaxGST")]
        public ActionResult<GetTaxGstResponse> GetTaxGST([FromBody] GetTaxGstRequest Request)
        {
            if (ModelState.IsValid)
            {
                GetTaxGstResponse objResponse = new GetTaxGstResponse();
                objResponse = Manager.GetTaxGST(Request);
                return objResponse;
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetAutoAllocation")]
        public ActionResult<LoanKnockOffReceivableResponse> GetAutoAllocation([FromBody] LoanNoSearchRequest Request)
        {
            if (ModelState.IsValid)
            {
                LoanKnockOffReceivableResponse objResponse = new LoanKnockOffReceivableResponse();
                objResponse = Manager.GetAutoAllocation(Request);
                return objResponse;
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("KnockOffRequest")]
        public ActionResult<CollectionReversalResponse> Post([FromBody]KnockOffRequest Request)
        {
            if (ModelState.IsValid)
            {
                CollectionReversalManager collectionReversalManager = new CollectionReversalManager();

                return Ok(Manager.KnockOffRequest(Request));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        //[HttpPost("KnockOffRequest")]
        //public ActionResult<CollectionReversalResponse> Post([FromBody]KnockOffRequest Request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        CollectionReversalManager collectionReversalManager = new CollectionReversalManager();

        //        return Ok(Manager.KnockOffRequest(Request));

        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}

        [HttpPost("GetKnockOffRequest")]
        public ActionResult<KnockOffGetResponse> GetKnockOffRequest([FromBody]SearchLoanRequest Request)
        {
            if (ModelState.IsValid)
            {
                KnockOffGetResponse objResponse = new KnockOffGetResponse();
                objResponse = Manager.GetKnockOffRequest(Request);
                return objResponse;

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetKnockoffDtl")]
        public ActionResult<LoanKnockOffReceivableResponse> GetKnockoffDtl([FromBody] KnockoffGetRequest Request)
        {
            if (ModelState.IsValid)
            {
                LoanKnockOffReceivableResponse objResponse = new LoanKnockOffReceivableResponse();
                objResponse = Manager.GetKnockoffDtl(Request);
                return objResponse;

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("KnockOffApproval")]
        public ActionResult<CollectionReversalResponse> Post([FromBody]KnockOffApprovalRequest collReversalApprovalRequest)
        {
            if (ModelState.IsValid)
            {
                CollReversalApprovalManager collReversalApprovalManager = new CollReversalApprovalManager();

                return Ok(Manager.CollectionReversalApproval(collReversalApprovalRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("KnockOffCancel")]
        public ActionResult<CollectionReversalResponse> KnockOffCancel([FromBody] KnockOffApprovalRequest collReversalApprovalRequest)
        {
            if (ModelState.IsValid)
            {
                CollReversalApprovalManager collReversalApprovalManager = new CollReversalApprovalManager();

                return Ok(Manager.KnockOffCancel(collReversalApprovalRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("KnockOffCancelApproval")]
        public ActionResult<CollectionReversalResponse> KnockOffCancelApproval([FromBody] KnockOffApprovalRequest collReversalApprovalRequest)
        {
            if (ModelState.IsValid)
            {
                CollReversalApprovalManager collReversalApprovalManager = new CollReversalApprovalManager();

                return Ok(Manager.KnockOffCancelApproval(collReversalApprovalRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetRefundLoanDetails")]
        public ActionResult<SearchLoanResponse> Get([FromBody] SearchLoanRequest Request)
        {
            if (ModelState.IsValid)
            {
                SearchLoanResponse objResponse = new SearchLoanResponse();
                objResponse = Manager.GetLoanDtlRefund(Request);
                return objResponse;
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetLoanAmount")]
        public ActionResult<KnockOffResponse> Gett([FromBody] SearchLoanRequest Request)
        {
            if (ModelState.IsValid)
            {
                KnockOffResponse objResponse = new KnockOffResponse();
                objResponse = Manager.GetBalanceDtl(Request);
                return objResponse;
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
