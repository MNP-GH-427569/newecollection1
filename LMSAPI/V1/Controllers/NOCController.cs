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
    [Route("api/v1/NOCUpdate")]
    public class NOCController : Controller
    {
        [HttpPost]
        public ActionResult<NOCResponse> Post([FromBody]NOCRequest nOCRequest)
        {
            if (ModelState.IsValid)
            {
                NOCManager nOCManager = new NOCManager();
                return Ok(nOCManager.AddNOC(nOCRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanData")]
        public ActionResult<InstCollectionResponse> Get([FromQuery]LoanSearchRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                NOCManager nOCManager = new NOCManager();
                return Ok(nOCManager.GetLoanData(loanSearchRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("CheckLoanExistsForInventoryID")]
        public ActionResult<NOCResponse> Get(string inventoryID)
        {
            if (ModelState.IsValid)
            {
                NOCManager nOCManager = new NOCManager();
                return Ok(nOCManager.CheckLoanExistsForInventoryID(inventoryID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getNOCCount")]
        public ActionResult<NOCResponse> GetNOCCount(string loanID,string user_id)
        {
            if (ModelState.IsValid)
            {
                NOCManager nOCManager = new NOCManager();
                return Ok(nOCManager.GetNOCCount(loanID, user_id));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
