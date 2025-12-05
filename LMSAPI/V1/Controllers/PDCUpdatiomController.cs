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
    [Route("api/v1/PDCUpdation")]
    public class PDCUpdationController : Controller
    {
        [HttpGet("getInstNoList")]
        public ActionResult<PDCUpdationResponse> Get(string loanID)
        {
            if (ModelState.IsValid)
            {
                PDCUpdationManager pdcUpdationManager = new PDCUpdationManager();
                return Ok(pdcUpdationManager.GetInstNoList(loanID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getPDCList")]
        public ActionResult<PDCUpdationResponse> Get(string loanID, int flag, string effectiveDt)
        {
            if (ModelState.IsValid)
            {
                PDCUpdationManager pdcUpdationManager = new PDCUpdationManager();
                return Ok(pdcUpdationManager.GetPDCData(loanID, flag, effectiveDt));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdatePDCData")]
        public ActionResult<PDCUpdationResponse> Post([FromBody]PDCUpdateRequest pDCUpdateRequest)
        {
            if (ModelState.IsValid)
            {
                PDCUpdationManager pdcUpdationManager = new PDCUpdationManager();
                return Ok(pdcUpdationManager.UpdatePDCData(pDCUpdateRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("AddPDCData")]
        public ActionResult<PDCUpdationResponse> Add([FromBody]PDCAddRequest request)
        {
            if (ModelState.IsValid)
            {
                PDCUpdationManager pdcUpdationManager = new PDCUpdationManager();
                return Ok(pdcUpdationManager.AddPDC(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getPDCByApplication")]
        public ActionResult<PDCUpdationResponse> GetPDC(string applicationID)
        {
            if (ModelState.IsValid)
            {
                PDCUpdationManager pdcUpdationManager = new PDCUpdationManager();
                return Ok(pdcUpdationManager.GetPDCByApplication(applicationID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getPreviousApplicationDtl")]
        public ActionResult<PreviousDataResponse> PreviousData(string applicationID)
        {
            if (ModelState.IsValid)
            {
                PDCUpdationManager pdcUpdationManager = new PDCUpdationManager();
                return Ok(pdcUpdationManager.GetPreviousPdcDtl(applicationID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("UpdateChequeReUse")]
        public ActionResult<ChequeResponse> Post([FromBody]ChequeRequest Request)
        {
            if (ModelState.IsValid)
            {
                PDCUpdationManager pdcUpdationManager = new PDCUpdationManager();
                return Ok(pdcUpdationManager.UpdateChequeDtl(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("SwapPDC")]
        public ActionResult<ChequeResponse> update([FromBody]PDCSwapRequest Request)
        {
            if (ModelState.IsValid)
            {
                PDCUpdationManager pdcUpdationManager = new PDCUpdationManager();
                return Ok(pdcUpdationManager.swappingPDC(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetPDCByStatus")]
        public ActionResult<GetPDCByStatusResponse> getData([FromBody]GetPDCByStatusRequest Request)
        {
            if (ModelState.IsValid)
            {
                PDCUpdationManager pdcUpdationManager = new PDCUpdationManager();
                return Ok(pdcUpdationManager.getbyStatus(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
