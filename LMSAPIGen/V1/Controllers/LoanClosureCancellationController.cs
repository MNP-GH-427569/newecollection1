using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/LoanClosureCancellation")]
    public class LoanClosureCancellationController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getLoanDataaftersettlement")]
        public ActionResult<LoanClosureCancellationResponse> getLoanDataaftersettlement([FromQuery]LoanSearchRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                string searchtype = generalUtility.DecryptPassword(loanSearchRequest.SEARCH_TYPE);
                string searchdata = generalUtility.DecryptPassword(loanSearchRequest.SEARCH_DATA);
                string firmid = generalUtility.DecryptPassword(loanSearchRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(loanSearchRequest.PRODUCT_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanClosureCancellation/getLoanDataaftersettlement?SEARCH_TYPE=" + searchtype + "&SEARCH_DATA=" + searchdata + "&FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //LoanClosureCancellationResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanClosureCancellationResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanDataaftersettlement1")]
        public ActionResult<LoanClosureCancellationResponse> getLoanDataaftersettlement1([FromQuery]LoanSearchRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                string searchtype = generalUtility.DecryptPassword(loanSearchRequest.SEARCH_TYPE);
                string searchdata = generalUtility.DecryptPassword(loanSearchRequest.SEARCH_DATA);
                string firmid = generalUtility.DecryptPassword(loanSearchRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(loanSearchRequest.PRODUCT_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanClosureCancellation/getLoanDataaftersettlement1?SEARCH_TYPE=" + searchtype + "&SEARCH_DATA=" + searchdata + "&FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //LoanClosureCancellationResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanClosureCancellationResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanClosureCancellationData")]
        public ActionResult<getLoanClosureCancellationDataResponse> getLoanClosureCancellationData([FromQuery]LoanClosureCancellationRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(loanSearchRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(loanSearchRequest.Product_ID);
                string branchid = generalUtility.DecryptPassword(loanSearchRequest.BRANCH_ID);
                string loanid = generalUtility.DecryptPassword(loanSearchRequest.LOAN_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int branchid1 = Convert.ToInt32(branchid);
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanClosureCancellation/getLoanClosureCancellationData?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "&BRANCH_ID=" + branchid1 + "&LOAN_ID=" + loanid + "";
                //getLoanClosureCancellationDataResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<getLoanClosureCancellationDataResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanClosureCancellationDataforApproval")]
        public ActionResult<getLoanClosureCancellationDataApprovalResponse> getLoanClosureCancellationDataforApproval([FromQuery]LoanClosureCancellationRequest request)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(request.FIRM_ID);
                string productid = generalUtility.DecryptPassword(request.Product_ID);
                string branchid = generalUtility.DecryptPassword(request.BRANCH_ID);
                string loanid = generalUtility.DecryptPassword(request.LOAN_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int branchid1 = Convert.ToInt32(branchid);
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanClosureCancellation/getLoanClosureCancellationDataforApproval?FIRM_ID=" + firmid1 + "&Product_ID=" + productid1 + "&BRANCH_ID=" + branchid1 + "&LOAN_ID=" + loanid + "";
                //getLoanClosureCancellationDataApprovalResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<getLoanClosureCancellationDataApprovalResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("PostLoanClosureCancellation")]
        public ActionResult<PostLoanClosureCancellationDataResponse> PostLoanClosureCancellation([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanClosureCancellation/PostLoanClosureCancellation";
                //PostLoanClosureCancellationDataResponse response = generalUtility.InvokePostHttpClient<PostLoanClosureCancellationDataResponse, PostLoanCancellationRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanClosureCancellationTerminationviewer")]
        public ActionResult<getLoanClosureCancellationTerminationviewerResponse> getLoanClosureCancellationTerminationviewer([FromQuery]LoanClosureCancellationRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(loanSearchRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(loanSearchRequest.Product_ID);
                string branchid = generalUtility.DecryptPassword(loanSearchRequest.BRANCH_ID);
                string loanid = generalUtility.DecryptPassword(loanSearchRequest.LOAN_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int branchid1 = Convert.ToInt32(branchid);
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanClosureCancellation/getLoanClosureCancellationTerminationviewer?FIRM_ID=" + firmid1 + "&Product_ID=" + productid1 + "&BRANCH_ID=" + branchid1 + "&LOAN_ID=" + loanid + "";
                //getLoanClosureCancellationTerminationviewerResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<getLoanClosureCancellationTerminationviewerResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getLoanClosureCancellationTerminationviewer1")]
        public ActionResult<getLoanClosureCancellationTerminationviewerResponse1> getLoanClosureCancellationTerminationviewer1([FromQuery]LoanClosureCancellationRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(loanSearchRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(loanSearchRequest.Product_ID);
                string branchid = generalUtility.DecryptPassword(loanSearchRequest.BRANCH_ID);
                string loanid = generalUtility.DecryptPassword(loanSearchRequest.LOAN_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int branchid1 = Convert.ToInt32(branchid);
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanClosureCancellation/getLoanClosureCancellationTerminationviewer1?FIRM_ID=" + firmid1 + "&Product_ID=" + productid1 + "&BRANCH_ID=" + branchid1 + "&LOAN_ID=" + loanid + "";
                //getLoanClosureCancellationTerminationviewerResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<getLoanClosureCancellationTerminationviewerResponse>(Uri, null);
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
