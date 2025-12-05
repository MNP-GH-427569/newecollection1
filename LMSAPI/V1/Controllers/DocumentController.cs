using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/Documents")]
    public class DocumentController : Controller
    {
        [HttpGet]
        public ActionResult<DocumentResponse> Get([FromQuery]GeneralRequest generalRequest, int flag)
        {
            if (ModelState.IsValid)
            {
                DocumentManager documentManager = new DocumentManager();
                return Ok(documentManager.GetDocuments(flag, generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("DocumentType")]
        public ActionResult<DocumentResponse> GetDocType([FromQuery] int documentid)
        {
            if (ModelState.IsValid)
            {
                DocumentManager documentManager = new DocumentManager();
                return Ok(documentManager.GetDocumentType(documentid));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<DocumentResponse> Post([FromBody]DocumentRequest documentRequest)
        {
            if (ModelState.IsValid)
            {
                DocumentManager documentManager = new DocumentManager();
                return Ok(documentManager.AddDocuments(documentRequest));
                //return Ok(documentManager.AddDocument(documentRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateDocuments")]
        public ActionResult<DocumentResponse> Put([FromBody]DocumentRequest documentRequest)
        {
            if (ModelState.IsValid)
            {
                DocumentManager documentManager = new DocumentManager();
                return Ok(documentManager.UpdateDocuments(documentRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteDocuments")]
        public ActionResult<DocumentResponse> Patch([FromBody]DocumentRequest documentRequest)
        {
            if (ModelState.IsValid)
            {
                DocumentManager documentManager = new DocumentManager();
                return Ok(documentManager.DeleteDocuments(documentRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getDVUCaseSearchData")]
        public ActionResult<CommonMasterReponse> getDVUCaseSearchData(int firmID)
        {
            if (ModelState.IsValid)
            {
                DocumentManager documentManager = new DocumentManager();
                return Ok(documentManager.getDVUCaseSearchData(firmID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("LoanDocuments")]
        public ActionResult<ApplicationDocumentsEntryResponse>Post([FromBody]ApplicationDocumentsEntryRequest Request)
        {
            if (ModelState.IsValid)
            {
                ApplicationDocumentsEntryManager applicationDocumentsEntryManager = new ApplicationDocumentsEntryManager();
                ApplicationDocumentsEntryResponse applicationDocumentsEntryResponse = applicationDocumentsEntryManager.AddDocuments(Request);
                return Ok(applicationDocumentsEntryResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
