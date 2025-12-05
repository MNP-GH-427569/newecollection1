using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]

    [Route("api/[controller]")]
    [ApiController]
    public class GoldBackTractorController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();


        [HttpGet("Goldback")]
        public ActionResult<GoldbackResponse> Get([FromQuery]GoldbackRequest goldbackReportRequest)
        {
            if (ModelState.IsValid)
            {
                string Loan_Id = generalUtility.DecryptPassword(goldbackReportRequest.Loan_Id);

                string Uri = appConfiguration.BaseUrlGen + "v1/GoldBackTractor?Loan_Id=" +Loan_Id + "";
                // GoldbackResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GoldbackResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);

                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }




        [HttpPost("GbRequest")]
        public ActionResult<GoldTractorResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;

                string Uri = appConfiguration.BaseUrlGen + "v1/GoldBackTractor/GbRequest";
                // GoldTractorResponse response = generalUtility.InvokePostHttpClient<GoldTractorResponse, GoldTractorRequest>(goldtractorRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);


                return Ok(response);


            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("InstallmentGBMaker")]
        public ActionResult<InstCollectionResponse> InstallmentGBMaker([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;

                string Uri = appConfiguration.BaseUrlGen + "v1/GoldBackTractor/InstallmentGBMaker";
                // GoldTractorResponse response = generalUtility.InvokePostHttpClient<GoldTractorResponse, GoldTractorRequest>(goldtractorRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);


                return Ok(response);


            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("InstallmentGBChekerGet")]
        public ActionResult<InstallmentGBMakerGetResponse> InstallmentGBChekerGet([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;

                string Uri = appConfiguration.BaseUrlGen + "v1/GoldBackTractor/InstallmentGBChekerGet";
                // GoldTractorResponse response = generalUtility.InvokePostHttpClient<GoldTractorResponse, GoldTractorRequest>(goldtractorRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);


                return Ok(response);


            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("InstallmentGBCheker")]
        public ActionResult<InstCollectionResponse> InstallmentGBCheker([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;

                string Uri = appConfiguration.BaseUrlGen + "v1/GoldBackTractor/InstallmentGBCheker";
                // GoldTractorResponse response = generalUtility.InvokePostHttpClient<GoldTractorResponse, GoldTractorRequest>(goldtractorRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);


                return Ok(response);


            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("ApprovalSearch")]
        public ActionResult<GbSearchApprovalResponse> Postt([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {

                string str = Request.inputdata;

                string Uri = appConfiguration.BaseUrlGen + "v1/GoldBackTractor/ApprovalSearch";
               // GoldbackResponse response = generalUtility.InvokePostHttpClient<GoldbackResponse, GoldbackRequest>(goldtractorRequest,Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);


                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }




        [HttpPost("GoldTractorApproval")]
        public ActionResult<GoldTractorResponse> Posts([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {

                string str = Request.inputdata;

                string Uri = appConfiguration.BaseUrlGen + "v1/GoldBackTractor/GoldTractorApproval";
               // GoldbackResponse response = generalUtility.InvokePostHttpClient<GoldbackResponse, GoldTractorRequestt>(goldtractorRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);


                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("GoldTractorReject")]
        public ActionResult<GoldTractorResponse> Posst([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {

                string str = Request.inputdata;

                string Uri = appConfiguration.BaseUrlGen + "v1/GoldBackTractor/GoldTractorReject";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);

                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpPost("GoldTractorRepayment")]
        public ActionResult<GoldTractorRepaymentResponse> Poost([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {

                string str = Request.inputdata;

                string Uri = appConfiguration.BaseUrlGen + "v1/GoldBackTractor/GoldTractorRepayment";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);

                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }




        [HttpPost("RepayGetData")]
        public ActionResult<RepayResponse> Posstt([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {

                string str = Request.inputdata;

                string Uri = appConfiguration.BaseUrlGen + "v1/GoldBackTractor/RepayGetData";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);

                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }





        [HttpPost("InstallmentConfirm")]
        public ActionResult<GoldTractorResponse> Pos([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {

                string str = Request.inputdata;

                string Uri = appConfiguration.BaseUrlGen + "v1/GoldBackTractor/InstallmentConfirm";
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
