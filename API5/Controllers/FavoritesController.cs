using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API5.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/favorites")]
    public class FavoritesController : ControllerBase
    {
        private readonly IUnitOfWork _uow;

        public FavoritesController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        [HttpPost("{carId}")]
        public async Task<IActionResult> AddFavorite(int carId)
        {
            var userId = int.Parse(User.FindFirst("UserId")!.Value);

            var fav = new FavoriteCar { UserId = userId, CarId = carId };

            await _uow.FavoriteCars.AddAsync(fav);
            await _uow.CommitAsync();

            return Ok("Added to favorites");
        }
    }
}
