using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;

namespace LMSAPI.V1.Controllers
{

    [Route("api/v1/[controller]")]
    [ApiController]
    public class GoldBackTractorController : ControllerBase
    {
        [HttpGet]
        public ActionResult<GoldbackResponse> Get([FromQuery]GoldbackRequest goldbackReportRequest)
        {
            if (ModelState.IsValid)
            {
                GoldbackManager goldbackManager = new GoldbackManager();

                return Ok(goldbackManager.Goldback(goldbackReportRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }




        [HttpPost("GbRequest")]
        public ActionResult<GoldTractorResponse> Post([FromBody]GoldTractorRequest goldtractorRequest)
        {
            if (ModelState.IsValid)
            {
                GoldbackManager goldtractorManager = new GoldbackManager();

                return Ok(goldtractorManager.GoldTractor(goldtractorRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }




        [HttpPost("ApprovalSearch")]
        public ActionResult<GbSearchApprovalResponse> Postt([FromBody]GoldbackRequest goldbackReportRequest)
        {
            if (ModelState.IsValid)
            {
                GoldbackManager goldapprovalManager = new GoldbackManager();

                return Ok(goldapprovalManager.Goldapproval(goldbackReportRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("InstallmentGBMaker")]
        public ActionResult<InstCollectionResponse> Post([FromBody]CollectionRequestGB collectionRequest)
        {
            if (ModelState.IsValid)
            {
                GoldbackManager goldtractorManager = new GoldbackManager();
                return Ok(goldtractorManager.AddInstCollection(collectionRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("InstallmentGBCheker")]
        public ActionResult<InstCollectionResponse> InstallmentGBCheker([FromBody]CollectionRequestAprGb collectionRequest)
        {
            if (ModelState.IsValid)
            {
                GoldbackManager goldtractorManager = new GoldbackManager();
                return Ok(goldtractorManager.AddInstCollection(collectionRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("InstallmentGBChekerGet")]
        public ActionResult<InstallmentGBMakerGetResponse> InstallmentGBChekerGet([FromBody]InstallmentGBMakerGetRequest Request)
        {
            if (ModelState.IsValid)
            {
                GoldbackManager goldtractorManager = new GoldbackManager();
                return Ok(goldtractorManager.InstallmentGBChekerGet(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("GoldTractorApproval")]
        public ActionResult<GoldTractorResponse> Postt([FromBody]GoldTractorRequestt goldtractorRequest)
        {
            if (ModelState.IsValid)
            {
                GoldbackManager goldtractorManager = new GoldbackManager();

                return Ok(goldtractorManager.GoldTractorApproval(goldtractorRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpPost("GoldTractorReject")]
        public ActionResult<GoldTractorResponse> Posts([FromBody]GoldTractorRequestt goldtractorRequest)
        {
            if (ModelState.IsValid)
            {
                GoldbackManager goldtractorManager = new GoldbackManager();

                return Ok(goldtractorManager.GoldTractorReject(goldtractorRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpPost("GoldTractorRepayment")]
        public ActionResult<GoldTractorRepaymentResponse> Postts([FromBody]GoldTractorRepaymentRequestt goldtractorrepaymentRequest)
        {
            if (ModelState.IsValid)
            {
                GoldbackManager goldtractorManager = new GoldbackManager();

                return Ok(goldtractorManager.GoldTractorRepayment(goldtractorrepaymentRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        





        [HttpPost("InstallmentConfirm")]
        public ActionResult<GoldTractorResponse> Post([FromBody]InstallmentRequest installmentrqst)
        {
            if (ModelState.IsValid)
            {
                GoldbackManager goldtractorManager = new GoldbackManager();

                return Ok(goldtractorManager.InstallmentConfirm(installmentrqst));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }






        [HttpPost("RepayGetData")]
        public ActionResult<RepayResponse> Post([FromBody]RepayGrequest RepayGrequest)
        {
            if (ModelState.IsValid)
            {
                GoldbackManager goldtractorManager = new GoldbackManager();

                return Ok(goldtractorManager.RepayGetdata(RepayGrequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }






    }
}