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
    [Route("api/v1/Closedloan")]
    [ApiController]
    public class ClosedloanController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost("GetClosedloanDetail")]
        public ActionResult<ClosedloandetailResponse> GetClosedloanDetail([FromBody]EncryptedRequest Request)
            {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Closedloan/GetClosedloanDetail";
                //ClosedloandetailResponse response = generalUtility.InvokePostHttpClient<ClosedloandetailResponse, ClosedloanGetdetailRequest>(closedloanGetdetailRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetClosedloanDetails1")]
        public ActionResult<ClosedloandetailResponse> GetClosedloanDetails1([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Closedloan/GetClosedloanDetails1";
                //ClosedloandetailResponse response = generalUtility.InvokePostHttpClient<ClosedloandetailResponse, ClosedloanGetdetailRequest>(closedloanGetdetailRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("ClosedloanCollection")]
        public ActionResult<InstCollectionResponse> PostClosedloanCollection([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Closedloan/ClosedloanCollection";
                //InstCollectionResponse response = generalUtility.InvokePostHttpClient<InstCollectionResponse, CollectionRequest>(collectionRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("ClosedloanCollection1")]
        public ActionResult<InstCollectionResponse> PostClosedloanCollection1([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Closedloan/ClosedloanCollection1";
                //InstCollectionResponse response = generalUtility.InvokePostHttpClient<InstCollectionResponse, CollectionRequest>(collectionRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetClosedLoanTerminationviewer")]
        public ActionResult<GetClosedLoanTerminationviewerResponse> GetClosedLoanTerminationviewer([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Closedloan/GetClosedLoanTerminationviewer";
                //GetClosedLoanTerminationviewerResponse response = generalUtility.InvokePostHttpClient<GetClosedLoanTerminationviewerResponse, LoanClosureCancellationRequest>(loanClosureCancellationRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("JsuitCostConfirmation")]
        public ActionResult<EncryptedResponse> JsuitCostConfirmation([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Closedloan/JsuitCostConfirmation";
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
