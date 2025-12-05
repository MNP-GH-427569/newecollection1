using System;
using System.Collections.Generic;
using System.Linq;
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
    [Route("api/v1/DocumentCategory")]
    public class DocumentCategoryController : ControllerBase
    {
        [HttpPost]
        public ActionResult<DocumentResponse> Post([FromBody]DocumentFunctionRequest documentRequest)
        {
            if (ModelState.IsValid)
            {
                DocumentFunctionManager documentManager = new DocumentFunctionManager();
                return Ok(documentManager.AddDocumentCategoryMapping(documentRequest));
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
                DocumentFunctionManager documentManager = new DocumentFunctionManager();
                return Ok(documentManager.GetDocumentCategoryById(docRequest));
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
                DocumentFunctionManager documentManager = new DocumentFunctionManager();
                return Ok(documentManager.GetDocumentCategory());
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateDocument")]
        public ActionResult<SchemeResponse> Put([FromBody]DocumentUpdateRequest documentRequest)
        {
            DocumentFunctionManager documentManager = new DocumentFunctionManager();
            if (ModelState.IsValid)
            {
                return Ok(documentManager.UpdateDocumentCategory(documentRequest));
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
                DocumentFunctionManager documentManager = new DocumentFunctionManager();
                return Ok(documentManager.GetDocumentCheckList(docRequest));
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
                DocumentFunctionManager documentManager = new DocumentFunctionManager();
                return Ok(documentManager.GetPDDocumentList(docRequest));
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
                DocumentFunctionManager documentManager = new DocumentFunctionManager();
                return Ok(documentManager.GetDocumentFunctionList(docRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}