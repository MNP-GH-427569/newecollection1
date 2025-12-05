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
    [Route("api/v1/KnockOff")]
    public class KnockOffController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        //[HttpPost("GetLoanDetails")]
        //public ActionResult<SearchLoanResponse> Add([FromBody]SearchLoanRequest Request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        string Uri = appConfiguration.BaseUrlGen + "v1/KnockOff/GetLoanDetails";
        //        SearchLoanResponse response = generalUtility.InvokePostHttpClient<SearchLoanResponse, SearchLoanRequest>(Request, Uri);
        //        return Ok(response);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}

        //[HttpPost("GetRefundLoanDetails")]
        //public ActionResult<SearchLoanResponse> Gett([FromBody]SearchLoanRequest Request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        string Uri = appConfiguration.BaseUrlGen + "v1/KnockOff/GetRefundLoanDetails";
        //        SearchLoanResponse response = generalUtility.InvokePostHttpClient<SearchLoanResponse, SearchLoanRequest>(Request, Uri);
        //        return Ok(response);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}

        //[HttpPost("GetLoanAmount")]
        //public ActionResult<KnockOffResponse> Get([FromBody]SearchLoanRequest Request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        string Uri = appConfiguration.BaseUrlGen + "v1/KnockOff/GetLoanAmount";
        //        KnockOffResponse response = generalUtility.InvokePostHttpClient<KnockOffResponse, SearchLoanRequest>(Request, Uri);
        //        return Ok(response);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}

        ////[HttpGet("getKnockoffData")]
        ////public ActionResult<CollectionDataResponse> Get([FromQuery]LoanDataRequest loanDataRequest)
        ////{
        ////    if (ModelState.IsValid)
        ////    {
        ////        CollectionReversalManager collectionReversalManager = new CollectionReversalManager();
        ////        return Ok(collectionReversalManager.GetCollectionData(loanDataRequest));
        ////    }
        ////    else
        ////    {
        ////        return BadRequest(ModelState);
        ////    }
        ////}

        //[HttpPost("KnockOffRequest")]
        //public ActionResult<CollectionReversalResponse> Post([FromBody]KnockOffRequest Request)
        //{
        //    if (ModelState.IsValid)
        //    {

        //        string Uri = appConfiguration.BaseUrlGen + "v1/KnockOff/KnockOffRequest";
        //        CollectionReversalResponse response = generalUtility.InvokePostHttpClient<CollectionReversalResponse, KnockOffRequest>(Request, Uri);
        //        return Ok(response);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}

        //[HttpPost("GetKnockOffRequest")]
        //public ActionResult<KnockOffGetResponse> GetAmount([FromBody]SearchLoanRequest Request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        string Uri = appConfiguration.BaseUrlGen + "v1/KnockOff/GetKnockOffRequest";
        //        KnockOffGetResponse response = generalUtility.InvokePostHttpClient<KnockOffGetResponse, SearchLoanRequest>(Request, Uri);
        //        return Ok(response);

        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        //[HttpPost("KnockOffApproval")]
        //public ActionResult<CollectionReversalResponse> Post([FromBody]KnockOffApprovalRequest Request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        string Uri = appConfiguration.BaseUrlGen + "v1/KnockOff/KnockOffApproval";
        //        CollectionReversalResponse response = generalUtility.InvokePostHttpClient<CollectionReversalResponse, KnockOffApprovalRequest>(Request, Uri);
        //        return Ok(response);

        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        [HttpPost("GetLoanDetails")]
        public ActionResult<SearchLoanResponse> GetLoanDetails([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/KnockOff/GetLoanDetails";
                //SearchLoanResponse response = generalUtility.InvokePostHttpClient<SearchLoanResponse, SearchLoanRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetPayables")]
        public ActionResult<LoanKnockOffPayableResponse> GetPayables([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/KnockOff/GetPayables";
                //LoanKnockOffPayableResponse response = generalUtility.InvokePostHttpClient<LoanKnockOffPayableResponse, LoanNoSearchRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetTaxGST")]
        public ActionResult<GetTaxGstResponse> GetTaxGST([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/KnockOff/GetTaxGST";
                //GetTaxGstResponse response = generalUtility.InvokePostHttpClient<GetTaxGstResponse, GetTaxGstRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetReceivables")]
        public ActionResult<LoanKnockOffReceivableResponse> GetReceivables([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/KnockOff/GetReceivables";
                //LoanKnockOffReceivableResponse response = generalUtility.InvokePostHttpClient<LoanKnockOffReceivableResponse, LoanNoSearchRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetAutoAllocation")]
        public ActionResult<LoanKnockOffReceivableResponse> GetAutoAllocation([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/KnockOff/GetAutoAllocation";
                //LoanKnockOffReceivableResponse response = generalUtility.InvokePostHttpClient<LoanKnockOffReceivableResponse, LoanNoSearchRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("KnockOffRequest")]
        public ActionResult<CollectionReversalResponse> KnockOffRequest([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/KnockOff/KnockOffRequest";
                //CollectionReversalResponse response = generalUtility.InvokePostHttpClient<CollectionReversalResponse, KnockOffRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetKnockOffRequest")]
        public ActionResult<KnockOffGetResponse> GetKnockOffRequest([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/KnockOff/GetKnockOffRequest";
                //KnockOffGetResponse response = generalUtility.InvokePostHttpClient<KnockOffGetResponse, SearchLoanRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetKnockoffDtl")]
        public ActionResult<LoanKnockOffReceivableResponse> GetKnockoffDtl([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/KnockOff/GetKnockoffDtl";
                //LoanKnockOffReceivableResponse response = generalUtility.InvokePostHttpClient<LoanKnockOffReceivableResponse, KnockoffGetRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("KnockOffApproval")]
        public ActionResult<CollectionReversalResponse> KnockOffApproval([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/KnockOff/KnockOffApproval";
                //CollectionReversalResponse response = generalUtility.InvokePostHttpClient<CollectionReversalResponse, KnockOffApprovalRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("KnockOffCancel")]
        public ActionResult<CollectionReversalResponse> KnockOffCancel([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/KnockOff/KnockOffCancel";
                //CollectionReversalResponse response = generalUtility.InvokePostHttpClient<CollectionReversalResponse, KnockOffApprovalRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("KnockOffCancelApproval")]
        public ActionResult<CollectionReversalResponse> KnockOffCancelApproval([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/KnockOff/KnockOffCancelApproval";
                //CollectionReversalResponse response = generalUtility.InvokePostHttpClient<CollectionReversalResponse, KnockOffApprovalRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetRefundLoanDetails")]
        public ActionResult<SearchLoanResponse> Gett([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/KnockOff/GetRefundLoanDetails";
                //SearchLoanResponse response = generalUtility.InvokePostHttpClient<SearchLoanResponse, SearchLoanRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetLoanAmount")]
        public ActionResult<KnockOffResponse> Get([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/KnockOff/GetLoanAmount";
                //KnockOffResponse response = generalUtility.InvokePostHttpClient<KnockOffResponse, SearchLoanRequest>(Request, Uri);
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
