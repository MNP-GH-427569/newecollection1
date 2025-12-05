using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/Scheme")]
    public class SchemeController : ControllerBase
    {
        SchemeManager schemeManager = new SchemeManager();
        [HttpPost]
        public ActionResult<SchemeResponse> Post([FromBody]SchemeRequest schemeRequest)
        {
            if (ModelState.IsValid)
            {
                return Ok(schemeManager.AddSchemes(schemeRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getSchemeData")]
        public ActionResult<SchemeResponse> Get([FromQuery]GeneralRequest generalRequest, int flag, int typeofscheme)
        {
            if (ModelState.IsValid)
            {
                return Ok(schemeManager.GetSchemeData(generalRequest, flag, typeofscheme));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getSchemeDetails")]
        public ActionResult<SchemeDetailsResponse> Get([FromQuery]FirmRequest firmRequest, int schemeID, int occupationId)
        {
            if (ModelState.IsValid)
            {
                return Ok(schemeManager.GetSchemeDetails(firmRequest, schemeID, occupationId));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getSchemeEmployement")]
        public ActionResult<SchemeDetailsResponse> GetEmployement([FromQuery]FirmRequest firmRequest, int schemeID)
        {
            if (ModelState.IsValid)
            {
                return Ok(schemeManager.GetSchemeEmployementList(firmRequest, schemeID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpGet("getSchemeDataDetails")]
        public ActionResult<SchemeDataResponse> Get([FromQuery]SchemeDataRequest schemeDataRequest)
        {
            if (ModelState.IsValid)
            {
                return Ok(schemeManager.GetSchemeDataDetails(schemeDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getSchemePolicyDetails")]
        public ActionResult<SchemeDataResponse> Get([FromQuery]SchemePolicyRequest schemePolicyRequest)
        {
            if (ModelState.IsValid)
            {
                return Ok(schemeManager.GetSchemePolicyDetails(schemePolicyRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateSchemes")]
        public ActionResult<SchemeResponse> Put([FromBody]SchemeRequest schemeRequest)
        {
            if (ModelState.IsValid)
            {
                return Ok(schemeManager.UpdateSchemes(schemeRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteSchemes")]
        public ActionResult<SchemeResponse> Patch([FromBody]SchemePatchRequest schemeRequest)
        {
            if (ModelState.IsValid)
            {
                return Ok(schemeManager.DeleteSchemes(schemeRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getSchemeFillData")]
        public ActionResult<SchemeResponse> Get([FromQuery]GeneralRequest generalRequest, int flag, int typeofscheme, int branchID)
        {
            if (ModelState.IsValid)
            {
                return Ok(schemeManager.GetSchemeFillData(generalRequest, flag, typeofscheme, branchID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}