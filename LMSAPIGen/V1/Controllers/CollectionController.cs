using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Utilities;
namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Route("api/v1/Collection")]
    [ApiController]
    public class CollectionController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpPost]
        public ActionResult<CollectionResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection";
                //CollectionResponse response = generalUtility.InvokePostHttpClient<CollectionResponse, CollectionRequest>(collectionRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanDetails")]
        public ActionResult<LoanDtlsResponse> Get([FromQuery]LoanGetDataRequest loanGetDataRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(loanGetDataRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(loanGetDataRequest.Product_ID);
                string loanid = generalUtility.DecryptPassword(loanGetDataRequest.LOAN_ID);
                string typeid = generalUtility.DecryptPassword(loanGetDataRequest.TYPE_ID);
                int firmid1=Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int typeid1 = Convert.ToInt32(typeid);
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection/getLoanDetails?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "&LOAN_ID=" + loanid + "&TYPE_ID=" + typeid1 + "";
                //LoanDtlsResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanDtlsResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanData")]
        public ActionResult<LoanSearchResponse> Get([FromQuery]LoanSearchRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                string searchtype = generalUtility.DecryptPassword(loanSearchRequest.SEARCH_TYPE);
                string searchdata = generalUtility.DecryptPassword(loanSearchRequest.SEARCH_DATA);
                string firmid = generalUtility.DecryptPassword(loanSearchRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(loanSearchRequest.PRODUCT_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection/getLoanData?SEARCH_TYPE=" + searchtype + "&SEARCH_DATA=" + searchdata + "&FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //LoanSearchResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanSearchResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("AddInstCollectionMfn")]
        public ActionResult<InstCollectionResponse> AddInstCollectionMfn([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection/AddInstCollectionMfn";
                //CollectionResponse response = generalUtility.InvokePostHttpClient<CollectionResponse, CollectionRequest>(collectionRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("InstCollectionList")]
        public ActionResult<CollectionResponse> PostDtl([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection/InstCollectionList";
                //CollectionResponse response = generalUtility.InvokePostHttpClient<CollectionResponse, CollectionListRequest>(collectionDataRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getPaymentModes")]
        public ActionResult<PaymentModeResponse> GetPaymode()
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection/getPaymentModes";
                //PaymentModeResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<PaymentModeResponse>(Uri, null);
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
