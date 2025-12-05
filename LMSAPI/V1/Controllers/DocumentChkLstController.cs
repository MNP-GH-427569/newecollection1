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
    [Route("api/v1/DocumentChkList")]
    public class DocumentChkLstController : Controller
    {
        [HttpGet("getDocumentChkLstData")]
        public ActionResult<DocumentChkLstResponse> Get([FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                DocumentChkLstManager documentChkLstManager = new DocumentChkLstManager();
                return Ok(documentChkLstManager.GetDocumentChkLst(generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDocumentChkDtlsData")]
        public ActionResult<DocumentChkDtlsResponse> Get([FromQuery]FirmRequest firmRequest, int document_check_list_id)
        {
            if (ModelState.IsValid)
            {
                DocumentChkLstManager documentChkLstManager = new DocumentChkLstManager();
                return Ok(documentChkLstManager.GetDocumentChkDtls(firmRequest, document_check_list_id));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDocumentDtls")]
        public ActionResult<DocumentChkDtlsResponse> Get([FromQuery]GeneralRequest generalRequest, int functionID)
        {
            if (ModelState.IsValid)
            {
                DocumentChkLstManager documentChkLstManager = new DocumentChkLstManager();
                return Ok(documentChkLstManager.GetDocumentDtls(generalRequest, functionID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<DocumentChkLstResponse> Post([FromBody]DocumentChkLstRequest documentRequest)
        {
            if (ModelState.IsValid)
            {
                DocumentChkLstManager documentChkLstManager = new DocumentChkLstManager();
                return Ok(documentChkLstManager.AddDocumentsChkLst(documentRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateDocumentChkList")]
        public ActionResult<DocumentResponse> Put([FromBody]DocumentChkLstRequest documentRequest)
        {
            if (ModelState.IsValid)
            {
                DocumentChkLstManager documentChkLstManager = new DocumentChkLstManager();
                return Ok(documentChkLstManager.UpdateDocumentsChkLst(documentRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteDocumentChkList")]
        public ActionResult<DocumentResponse> Patch([FromBody]DocumentChkLstRequest documentRequest)
        {
            if (ModelState.IsValid)
            {
                DocumentChkLstManager documentChkLstManager = new DocumentChkLstManager();
                return Ok(documentChkLstManager.DeleteDocumentsChkLst(documentRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
