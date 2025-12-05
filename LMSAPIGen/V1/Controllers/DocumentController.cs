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
    [Route("api/v1/Documents")]
    public class DocumentController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet]
        public ActionResult<DocumentResponse> Get([FromQuery]GeneralRequest generalRequest, string flag)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                string flag1 = generalUtility.DecryptPassword(flag);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int flag2 = Convert.ToInt32(flag1);
                string Uri = appConfiguration.BaseUrlGen + "v1/Documents?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "&flag=" + flag2 + "";
                //DocumentResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DocumentResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("DocumentType")]
        public ActionResult<DocumentResponse> GetDocType([FromQuery] string documentid)
        {
            if (ModelState.IsValid)
            {
                string documentid1 = generalUtility.DecryptPassword(documentid);
                int documentid2 = Convert.ToInt32(documentid1);
                string Uri = appConfiguration.BaseUrlGen + "v1/Documents/DocumentType?documentid=" + documentid2 + "";
                //DocumentResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DocumentResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<DocumentResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Documents";
                //DocumentResponse response = generalUtility.InvokePostHttpClient<DocumentResponse, DocumentRequest>(documentRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateDocuments")]
        public ActionResult<DocumentResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Documents/UpdateDocuments";
                //DocumentResponse response = generalUtility.InvokePostHttpClient<DocumentResponse, DocumentRequest>(documentRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteDocuments")]
        public ActionResult<DocumentResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Documents/DeleteDocuments";
                //DocumentResponse response = generalUtility.InvokePostHttpClient<DocumentResponse, DocumentRequest>(documentRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDVUCaseSearchData")]
        public ActionResult<CommonMasterReponse> getDVUCaseSearchData([FromQuery] string firmID)
        {
            if (ModelState.IsValid)
            {
                string firmID1 = generalUtility.DecryptPassword(firmID);
                int firmID2 = Convert.ToInt32(firmID1);
                string Uri = appConfiguration.BaseUrlGen + "v1/Documents/getDVUCaseSearchData?firmID=" + firmID2 + "";
                //CommonMasterReponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CommonMasterReponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("LoanDocuments")]
        public ActionResult<ApplicationDocumentsEntryResponse>Post1([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Documents/LoanDocuments";
                //ApplicationDocumentsEntryResponse response = generalUtility.InvokePostHttpClient<ApplicationDocumentsEntryResponse, ApplicationDocumentsEntryRequest>(Request, Uri);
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
