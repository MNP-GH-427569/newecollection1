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
    [Route("api/v1/CommonMaster")]
    [ApiController]
    public class CommonMasterController : Controller
    {
        [HttpGet]
        public ActionResult<CommonMasterReponse> Get([FromQuery]CommonMasterRequest commonMasterRequest)
        {
            if (ModelState.IsValid)
            {
                GeneralManager generalManager = new GeneralManager();
                return Ok(generalManager.GetCommonMasterData(commonMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getFunctionEventAccessData")]
        public ActionResult<FunctionEventAccessResponse> Get([FromQuery]FirmRequest firmRequest, int eventID, string empCode)
        {
            if (ModelState.IsValid)
            {
                GeneralManager generalManager = new GeneralManager();
                return Ok(generalManager.GetFunctionEventAccessData(firmRequest, eventID, empCode));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getFormData")]
        public ActionResult<FunctionEventAccessResponse> Get([FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                GeneralManager generalManager = new GeneralManager();
                return Ok(generalManager.GetFormData(generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
