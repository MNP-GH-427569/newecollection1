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
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ReportDetailsController : Controller
    {
        ReportDetailsManager manager = new ReportDetailsManager();
        [HttpGet("GenerateReport")]
        public ActionResult<GenerateReportResponse> GenerateRpt([FromQuery]GenerateReportRequests request)
        {
            if (ModelState.IsValid)
            {
                GenerateReportResponse loanApplicantResponse = manager.GenerateReport(request);
                return Ok(loanApplicantResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        //[HttpGet("GetNewDataReport")]
        //public ActionResult<GenerateNewReportResponse> GenerateNewDataRpt([FromQuery]GetNewDataReportRequest request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        GenerateNewReportResponse NewReportDataResponce = manager.GeneratneweReport(request);
        //        return Ok(NewReportDataResponce);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}



        //[HttpGet("GetAllReport")]
        //public ActionResult<GenerateAllReportResponse> GenerateRpt([FromQuery]GetNewDataReportRequest request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        GenerateAllReportResponse NewReportDataResponce = manager.GeneratReport(request);
        //        return Ok(NewReportDataResponce);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}





        //[HttpGet("DrillDownReports")]


        //public ActionResult<GenerateReportResponse> GenerateDrilldown([FromQuery]DrilldownReportsRequest request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        GenerateReportResponse loanApplicantResponse = manager.getDrilldows(request);
        //        return Ok(loanApplicantResponse);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}






        //[HttpGet("ReportDetailsByID")]


        //public ActionResult<GenerateReportResponse> GetbyID([FromQuery]DataByIdrequest request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        GenerateReportResponse loanApplicantResponse = manager.getDataById(request);
        //        return Ok(loanApplicantResponse);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}



        //[HttpGet("GenerateLevel3Report")]


        //public ActionResult<GenerateReportResponse> GetRptLevel3([FromQuery]DataByIdrequest request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        GenerateReportResponse loanApplicantResponse = manager.getReportLvl3(request);
        //        return Ok(loanApplicantResponse);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}





        //[HttpGet("ComboFill")]


        //public ActionResult<ComboFillResponse> Combofill([FromQuery]ComboFillRequest request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        ComboFillResponse loanApplicantResponse = manager.combofill(request);
        //        return Ok(loanApplicantResponse);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}


        //[HttpGet("getReportDetails")]
        //public ActionResult<ReportsDetailsResponse> GetReportDtl(int productId, int firmId)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        ReportDetailsManager reportManager = new ReportDetailsManager();
        //        return Ok(reportManager.GetReportDetails(productId, firmId));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
    }
}
