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
    [Route("api/v1/[controller]")]
    [ApiController]

    public class CollectionUpdationController : ControllerBase
    {
        [HttpPost("CollectionUpdation")]
        public ActionResult<CollectionUpdationResponse> CollectionUpdation([FromBody]CollectionUpdation1Request collectionUpdationRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionUpdationManager collectionUpdation = new CollectionUpdationManager();

                return Ok(collectionUpdation.CollectionUpdation(collectionUpdationRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }

        }

        [HttpPost("CollectionStatus")]
        public ActionResult<CollectionStatusResponse> CollectionStatus([FromBody]CollectionStatusRequest Request)
        {
            if (ModelState.IsValid)
            {
                CollectionUpdationManager collectionUpdation = new CollectionUpdationManager();

                return Ok(collectionUpdation.CollectionStatus(Request));

            }
            else
            {
                return BadRequest(ModelState);
            }

        }


        [HttpPost("CollectionStatusUpdation")]
        public ActionResult<CollectionStatusUpdationResponse> CollectionStatusUpdation([FromBody]CollectionStatusUpdationRequest Request)
        {
            if (ModelState.IsValid)
            {
                CollectionUpdationManager collectionUpdation = new CollectionUpdationManager();

                return Ok(collectionUpdation.CollectionStatusUpdation(Request));

            }
            else
            {
                return BadRequest(ModelState);
            }

        }

        [HttpPost("FCL")]
        public ActionResult<FCLResponse> FCL ([FromBody]FCLRequest Request)
        {
            if (ModelState.IsValid)
            {
                CollectionUpdationManager collectionUpdation = new CollectionUpdationManager();

                return Ok(collectionUpdation.FCL(Request));

            }
            else
            {
                return BadRequest(ModelState);
            }

        }
    }
}
