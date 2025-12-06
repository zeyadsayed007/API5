using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace API5.Controllers
{
    [ApiController]
    [Route("api/dealers")]
    public class DealersController : ControllerBase
    {
        private readonly ICarService _cars;

        public DealersController(ICarService cars)
        {
            _cars = cars;
        }

        [HttpGet]
        public async Task<IActionResult> GetDealers()
        {
            return Ok(await _cars.GetDealersAsync());
        }
    }   
}
