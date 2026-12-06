using Microsoft.AspNetCore.Mvc;

namespace ProcurementManagementWeb.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet]
        [Route("health")]
        public IActionResult Health() => Ok("Ok");
    }
}
