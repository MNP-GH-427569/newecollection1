using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LMSAPIGen.V1.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CibilSmsController : ControllerBase
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpPost("CibilSms")]
        public ActionResult<CibilSmsResponse> PaymentCancelRequest([FromBody]EncryptedRequest request)
        {
            if (ModelState.IsValid)
            {
                string str = request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CibilSms/CibilSms";
                EncryptedResponse response = generalUtility.InvokePostHttp21(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("LoanCount")]
        public ActionResult<LoanCountResponse> LoanCount([FromBody]EncryptedRequest request)
        {
            if (ModelState.IsValid)
            {
                string str = request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CibilSms/LoanCount";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("Search")]

        public ActionResult<SearchResponse> Search([FromBody]EncryptedRequest request)
        {
            if (ModelState.IsValid)
            {
                string str = request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CibilSms/Search";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("Dashboard")]

        public ActionResult<DashboardResponse> Dashboard([FromBody]EncryptedRequest request)
        {
            if (ModelState.IsValid)
            {
                string str = request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CibilSms/Dashboard";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("DashboardReport")]

        public ActionResult<DashboardReportssResponse> DashboardReport([FromBody]EncryptedRequest request)
        {
            if (ModelState.IsValid)
            {
                string str = request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CibilSms/DashboardReport";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("Report")]

        public ActionResult<ReportssResponse> Report([FromBody]EncryptedRequest request)
        {
            if (ModelState.IsValid)
            {
                string str = request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CibilSms/Report";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("Insert")]

        public ActionResult<InsertResponse> Insert([FromBody]EncryptedRequest request)
        {
            if (ModelState.IsValid)
            {
                string str = request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CibilSms/Insert";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}