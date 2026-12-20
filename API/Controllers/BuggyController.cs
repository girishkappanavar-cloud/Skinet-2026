

using API.DTOs;
using Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    public class BuggyController:BaseApiController
    {
        [HttpGet("unauthorized")]
        public IActionResult GetUnauthorized()
        {
            return Unauthorized();

            //  if not it will return 401 unauthorized error
        }

        [HttpGet("badrequest")]
        public IActionResult GetBadRequest()
        {
            return BadRequest("Not a good request");

            
        }
        


        [HttpGet("NotFound")]
        public IActionResult GetNotFound()
        {
            return NotFound();

            // if not it will return 404 not found error
        }

        [HttpGet("internalerror")]
        public IActionResult GetInternalError()
        {
            throw new Exception("this is a test exception");

           
        }

        [HttpPost("validationerror")]
        public IActionResult GetValidationError(CreateProductDto product)
        {
           return Ok();
           // this error tells which property was missing or invalid in the request body and it will return 400 bad request error
        }

     }
}
