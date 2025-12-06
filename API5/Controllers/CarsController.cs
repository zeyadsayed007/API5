namespace API5.Controllers
{
    [ApiController]
    [Route("api/cars")]
    public class CarsController : ControllerBase
    {
        private readonly ICarService _cars;

        public CarsController(ICarService cars)
        {
            _cars = cars;
        }

        [HttpGet]
        public async Task<IActionResult> GetCars([FromQuery] CarSpecParams param)
        {
            return Ok(await _cars.GetCarsAsync(param));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCar(int id)
        {
            return Ok(await _cars.GetCarByIdAsync(id));
        }
    }
}
