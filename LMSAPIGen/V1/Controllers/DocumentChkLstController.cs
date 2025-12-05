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
    [Route("api/v1/DocumentChkList")]
    public class DocumentChkLstController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();

        [HttpGet("getDocumentChkLstData")]
        public ActionResult<DocumentChkLstResponse> Get([FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/DocumentChkList/getDocumentChkLstData?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //DocumentChkLstResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DocumentChkLstResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDocumentChkDtlsData")]
        public ActionResult<DocumentChkDtlsResponse> Get([FromQuery]FirmRequest firmRequest, string document_check_list_id)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);
                string documentid = generalUtility.DecryptPassword(document_check_list_id);
                int firmid1 = Convert.ToInt32(firmid);
                int documentid1 = Convert.ToInt32(documentid);
                string Uri = appConfiguration.BaseUrlGen + "v1/DocumentChkList/getDocumentChkDtlsData?FIRM_ID=" + firmid1 + "&document_check_list_id=" + documentid1 + "";
                //DocumentChkDtlsResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DocumentChkDtlsResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDocumentDtls")]
        public ActionResult<DocumentChkDtlsResponse> Get([FromQuery]GeneralRequest generalRequest, string functionID)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                string functionID1 = generalUtility.DecryptPassword(functionID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int functionID2 = Convert.ToInt32(functionID1);
                string Uri = appConfiguration.BaseUrlGen + "v1/DocumentChkList/getDocumentDtls?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "&functionID=" + functionID2 + "";
                //DocumentChkDtlsResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DocumentChkDtlsResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<DocumentChkLstResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/DocumentChkList";
                //DocumentChkLstResponse response = generalUtility.InvokePostHttpClient<DocumentChkLstResponse, DocumentChkLstRequest>(documentRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateDocumentChkList")]
        public ActionResult<DocumentResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/DocumentChkList/UpdateDocumentChkList";
                //DocumentResponse response = generalUtility.InvokePostHttpClient<DocumentResponse, DocumentChkLstRequest>(documentRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteDocumentChkList")]
        public ActionResult<DocumentResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/DocumentChkList/DeleteDocumentChkList";
                //DocumentResponse response = generalUtility.InvokePostHttpClient<DocumentResponse, DocumentChkLstRequest>(documentRequest, Uri);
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
