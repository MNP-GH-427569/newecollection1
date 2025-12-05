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
    [Route("api/v1/Bank")]
    public class BankMasterController : Controller
    {
        [HttpGet("getBankData")]
        public ActionResult<BankMasterResponse> Get(FirmRequest firmRequest, int flag)
        {
            if (ModelState.IsValid)
            {
                BankMasterManager bankMasterManager = new BankMasterManager();
                return Ok(bankMasterManager.GetBankDetails(firmRequest, flag));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getBankBranchData")]
        public ActionResult<BankMasterResponse> Get(int bankID)
        {
            if (ModelState.IsValid)
            {
                BankMasterManager bankMasterManager = new BankMasterManager();
                return Ok(bankMasterManager.GetBankBranchDetails(bankID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getBankDetails")]
        public ActionResult<BankMasterResponse> Get(string ifscCode)
        {
            if (ModelState.IsValid)
            {
                BankMasterManager bankMasterManager = new BankMasterManager();
                return Ok(bankMasterManager.GetBankDetails(ifscCode));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<BankMasterResponse> Post([FromBody]BankMasterRequest bankMasterRequest)
        {
            if (ModelState.IsValid)
            {
                BankMasterManager bankMasterManager = new BankMasterManager();
                return Ok(bankMasterManager.AddBankData(bankMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateBank")]
        public ActionResult<BankMasterResponse> Put([FromBody]BankMasterRequest bankMasterRequest)
        {
            if (ModelState.IsValid)
            {
                BankMasterManager bankMasterManager = new BankMasterManager();
                return Ok(bankMasterManager.UpdateBankData(bankMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteBank")]
        public ActionResult<BankMasterResponse> Patch([FromBody]BankMasterRequest bankMasterRequest)
        {
            if (ModelState.IsValid)
            {
                BankMasterManager bankMasterManager = new BankMasterManager();
                return Ok(bankMasterManager.DeleteBankData(bankMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
