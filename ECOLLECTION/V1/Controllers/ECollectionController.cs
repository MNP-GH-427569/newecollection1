using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECOLLECTION.V1.BLL;
using ECOLLECTION.V1.Models.Request;
using ECOLLECTION.V1.Models.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECOLLECTION.V1.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]

    public class ECollectionController : ControllerBase
    {


        [HttpPost("ECollection")]
        public ActionResult<ECollectionResponse> Post([FromBody]ECollectionRequest ecollectionRequest)
        {
            if (ModelState.IsValid)
            {
                ECollectionManager ecollectionManager = new ECollectionManager();

                return Ok(ecollectionManager.Ecollection(ecollectionRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }

        }




        [HttpPost("PostCollection")]
        public ActionResult<PostCollectionResponse> Postt([FromBody]PostCollectionRequest postcollectionRequest)
        {
            if (ModelState.IsValid)
            {
                ECollectionManager ecollectionManager = new ECollectionManager();

                return Ok(ecollectionManager.Postcollection(postcollectionRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }

        }

        [HttpPost("GetLoanId")]
        public ActionResult<LoanIdResponse> posst([FromBody] LoanIdRequest obj)
        {
            if (ModelState.IsValid)
            {
                ECollectionManager ecollectionManager = new ECollectionManager();

                return Ok(ecollectionManager.getloanid(obj));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("InsertData")]
        public ActionResult<InsertCollectionRespose> posst([FromBody] InsertCollectionRequest obj)
        {
            if (ModelState.IsValid)
            {
                ECollectionManager ecollectionManager = new ECollectionManager();

                return Ok(ecollectionManager.InsertData(obj));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("Log")]
        public ActionResult<LogResponse> Posst([FromBody]LogRequest logRequest)
        {
            if (ModelState.IsValid)
            {
                ECollectionManager ecollectionManager = new ECollectionManager();

                return Ok(ecollectionManager.Log(logRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }

        }

        [HttpPost("Post1")]
        public ActionResult<Post1Response> Posstt([FromBody]Post1Request post1collectionRequest)
        {
            if (ModelState.IsValid)
            {
                ECollectionManager ecollectionManager = new ECollectionManager();

                return Ok(ecollectionManager.Post1(post1collectionRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }

        }


        [HttpPost("InsertToken")]
        public ActionResult<InsertTokenResponse> posst([FromBody] InsertTokenRequest obj)
        {
            if (ModelState.IsValid)
            {
                ECollectionManager ecollectionManager = new ECollectionManager();

                return Ok(ecollectionManager.InsertToken(obj));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }




        //[HttpPost("Logconnection")]
        //public ActionResult<LogcollectionResponse> Logconnection([FromBody]LogconnectionRequest logconnectionRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        ECollectionManager ecollectionManager = new ECollectionManager();

        //        return Ok(ecollectionManager.logconnection(logconnectionRequest));

        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }

        //}




        [HttpGet("Reinitiate")]

        public ActionResult<ReinitiateResponse> Reinitiate()
        {
            try
            {
                ECollectionManager ecollectionManager = new ECollectionManager();
                return Ok(ecollectionManager.Reinitiate());
            }
            catch (Exception ex)
            {

                return BadRequest();
            }
        }

    }
}

