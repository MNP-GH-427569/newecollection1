using System;
using System.Threading.Tasks;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/DocumentCategory")]
    public class DocumentCategoryController : ControllerBase
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpPost]
        public ActionResult<DocumentResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/DocumentCategory";
                //DocumentResponse response = generalUtility.InvokePostHttpClient<DocumentResponse, DocumentFunctionRequest>(documentRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet]
        public ActionResult<DocumentResponse> Get([FromQuery]DocumentCategoryRequest docRequest)
        {
            if (ModelState.IsValid)
            {
                string categoryid = generalUtility.DecryptPassword(docRequest.Category_ID);
                string productid = generalUtility.DecryptPassword(docRequest.product_id);
                int categoryid1 = Convert.ToInt32(categoryid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/DocumentCategory?Category_ID=" + categoryid1 + "&product_id=" + productid1 + "";
                //DocumentResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DocumentResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("Category")]
        public ActionResult<DocumentResponse> GetDocumentCategory()
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/DocumentCategory/Category";
                //DocumentResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DocumentResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateDocument")]
        public ActionResult<DocumentResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/DocumentCategory/UpdateDocument";
                //DocumentResponse response = generalUtility.InvokePostHttpClient<DocumentResponse, DocumentUpdateRequest>(documentRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("DocumentCheckList")]
        public ActionResult<DocumentResponse> GetDocumentCheckList([FromQuery]DocumentCategoryCheckRequest docRequest)
        {
            if (ModelState.IsValid)
            {
                string functionid = generalUtility.DecryptPassword(docRequest.Function_ID);
                string applicationid = generalUtility.DecryptPassword(docRequest.APPLICATION_ID);
                string flagid = generalUtility.DecryptPassword(docRequest.FLAG_ID);
                int functionid1 = Convert.ToInt32(functionid);
                int applicationid1 = Convert.ToInt32(applicationid);
                string Uri = appConfiguration.BaseUrlGen + "v1/DocumentCategory/DocumentCheckList?Function_ID=" + functionid1 + "&APPLICATION_ID=" + applicationid1 + "&FLAG_ID=" + flagid + "";
                //DocumentResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DocumentResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetDocumentList")]
        public ActionResult<DocumentResponse> GetPDDocumentList([FromQuery]DocumentListRequest docRequest)
        {
            if (ModelState.IsValid)
            {
                string loanid = generalUtility.DecryptPassword(docRequest.LOAN_ID);
                string flagid = generalUtility.DecryptPassword(docRequest.FLAG_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/DocumentCategory/GetDocumentList?LOAN_ID=" + loanid + "&FLAG_ID=" + flagid + "";
                //DocumentResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DocumentResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetDocumentFunctionList")]
        public ActionResult<DocumentResponse> GetDocumentFunctionList([FromQuery]CategoryFunctionDetailsRequest docRequest)
        {
            if (ModelState.IsValid)
            {
                string functionid = generalUtility.DecryptPassword(docRequest.Function_ID);
                int functionid1 = Convert.ToInt32(functionid);
                string Uri = appConfiguration.BaseUrlGen + "v1/DocumentCategory/GetDocumentFunctionList?Function_ID=" + functionid1 + "";
                //DocumentResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DocumentResponse>(Uri, null);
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