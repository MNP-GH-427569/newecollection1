using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Controllers
{

    [Produces("application/json")]
    [Route("api/v1/ExpenseEntry")]
    public class ExpenseEntryController : Controller
    {
        [HttpPost("ExpenseEntryPost")]
        public ActionResult<ExpenseEntryResponse> Post([FromBody]ExpenseEntryRequest request)
        {
            if (ModelState.IsValid)
            {
                ExpenseEntryManager manager = new ExpenseEntryManager();
                ExpenseEntryResponse Response = manager.ExpenseEntry(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
