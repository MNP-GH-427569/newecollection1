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
    [Route("api/v1/Holiday")]
    public class HolidayMasterController : Controller
    {

        [HttpGet("getHolidays")]
        public ActionResult<HolidayMasterResponse> Get(FirmRequest firmRequest)
        {
            if (ModelState.IsValid)
            {
                HolidayMasterManager holidayMasterManager = new HolidayMasterManager();
                return Ok(holidayMasterManager.GetHoliday(firmRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getbranches")]
        public ActionResult<BranchMasterResponse> Get([FromQuery]FirmRequest firmRequest, int stateID)
        {
            if (ModelState.IsValid)
            {
                HolidayMasterManager holidayMasterManager = new HolidayMasterManager();
                return Ok(holidayMasterManager.GetBranches(firmRequest, stateID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<HolidayMasterResponse> Post([FromBody]HolidayMasterRequest holidayMasterRequest)
        {
            if (ModelState.IsValid)
            {
                HolidayMasterManager holidayMasterManager = new HolidayMasterManager();
                return Ok(holidayMasterManager.AddHolidays(holidayMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateHoliday")]
        public ActionResult<HolidayMasterResponse> Put([FromBody]HolidayMasterRequest holidayMasterRequest)
        {
            if (ModelState.IsValid)
            {
                HolidayMasterManager holidayMasterManager = new HolidayMasterManager();
                return Ok(holidayMasterManager.UpdateHolidays(holidayMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteHoliday")]
        public ActionResult<HolidayMasterResponse> Patch([FromBody]HolidayMasterRequest holidayMasterRequest)
        {
            if (ModelState.IsValid)
            {
                HolidayMasterManager holidayMasterManager = new HolidayMasterManager();
                return Ok(holidayMasterManager.DeleteHolidays(holidayMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
