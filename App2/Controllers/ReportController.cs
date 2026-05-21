using App2.services;
using Microsoft.AspNetCore.Mvc;

namespace App2.Controllers
{
    //[ApiController]
    [Route("api/report")]
    public class ReportController : ControllerBase
    {
        private readonly ProductService _service;

        public ReportController(ProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var product = await _service.GetProduct();

            return Ok($"Report generated for {product?.ProductName}");
        }
    }
}
