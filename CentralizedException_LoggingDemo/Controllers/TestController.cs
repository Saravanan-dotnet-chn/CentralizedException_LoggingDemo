using Microsoft.AspNetCore.Mvc;

namespace CentralizedException_LoggingDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet("exception")]
        public IActionResult ThrowException()
        {
            throw new InvalidOperationException("This is a test exception");
        }

        [HttpGet("success")]
        public IActionResult GetSuccess()
        {
            return Ok("Everything works fine!");
        }
    }
}