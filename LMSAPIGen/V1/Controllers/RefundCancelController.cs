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
    [Route("api/v1/RefundCancel")]
    public class RefundCancelController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpGet("GetLoansForRefundCancel")]
        public ActionResult<GetLoanDetailsForRefundCancelResponse> Get([FromQuery]GetLoanDetailsForRefundCancelRequest Request)
        {
            if (ModelState.IsValid)
            {
                string loanno1 = generalUtility.DecryptPassword(Request.loanno);
                string refundid1 = generalUtility.DecryptPassword(Request.refundid);
                 string flag1 = generalUtility.DecryptPassword(Request. flag);


                string Uri = appConfiguration.BaseUrlGen + "v1/RefundCancel/GetLoansForRefundCancel?loanno="+ loanno1+ "&refundid="+Convert.ToInt32(refundid1) + "&flag=" + Convert.ToInt32(flag1)+"";
                // GetLoanDetailsForRefundCancelResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetLoanDetailsForRefundCancelResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }                                                                                                                                                                                                               
        }
        [HttpPost("RefundCancelRequest")]
        public ActionResult<RefundCancelResponse> RefundCancelRequest([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {

                string str = Request.inputdata;


                string Uri = appConfiguration.BaseUrlGen + "v1/RefundCancel/RefundCancelRequest ";
                //RefundCancelResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<RefundCancelResponse>(Uri, null);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GetLoansForRefundCancelApproval")]
        public ActionResult<GetLoansForRefundCancelApprovalResponse> GetLoansForRefundCancelApproval([FromQuery]GetLoansForRefundCancelApprovalRequest Request)
        {
            if (ModelState.IsValid)
            {

                string loanno1 = generalUtility.DecryptPassword(Request.loanno);
                string reqcancelid1 = generalUtility.DecryptPassword(Request.reqcancelid);
                string flag1 = generalUtility.DecryptPassword(Request.flag);

                string Uri = appConfiguration.BaseUrlGen + "v1/RefundCancel/GetLoansForRefundCancelApproval?loanno=" + loanno1 + "&flag=" +  flag1 + "&reqcancelid=" + reqcancelid1 + "";
                //GetLoansForRefundCancelApprovalResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetLoansForRefundCancelApprovalResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("RefundCancelApproval")]
        public ActionResult<RefundCancelResponse> RefundCancelApproval([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/RefundCancel/RefundCancelApproval";
                // RefundCancelResponse response = generalUtility.InvokePostHttpClient<RefundCancelResponse, RefundCancelApprovalRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }

}

