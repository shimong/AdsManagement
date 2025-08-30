using AdsManagement.Models;
using AdsManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace AdsManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdsController : ControllerBase
    {
        private readonly AdService _adService;
        private readonly CategoryService _categoryService;
        private readonly UserService _userService;

        public AdsController(AdService adService, CategoryService categoryService, UserService userService)
        {
            _adService = adService;
            _categoryService = categoryService;
            _userService = userService;
        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] string? category, [FromQuery] double? minPrice, [FromQuery] double? maxPrice)
        {
            var ads = _adService.GetAll();

            if (!string.IsNullOrEmpty(category))
                ads = ads.Where(a => a.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

            if (minPrice.HasValue)
                ads = ads.Where(a => a.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                ads = ads.Where(a => a.Price <= maxPrice.Value);

            return Ok(ads);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            var ad = _adService.GetById(id);
            return ad is null ? NotFound(new { message = "Ad not found" }) : Ok(ad);
        }

        private IActionResult ValidateAd(Ad ad)
        {
            if (string.IsNullOrWhiteSpace(ad.Title))
                return BadRequest(new { message = "Title is required" });

            if (string.IsNullOrWhiteSpace(ad.Description))
                return BadRequest(new { message = "Description is required" });

            if (ad.Price.HasValue && ad.Price < 0)
                return BadRequest(new { message = "Price cannot be negative" });

            if (!_categoryService.Exists(ad.Category))
                return BadRequest(new { message = $"Category '{ad.Category}' does not exist" });

            return null;
        }

        [HttpPost]
        public IActionResult Create(Ad ad)
        {
            var userName = User.Identity.Name;
            var user = _userService.GetUserByUsername(userName);

            if (user == null)
                return Unauthorized(new { message = "User not found" });

            var validationResult = ValidateAd(ad);
            if (validationResult != null)
                return validationResult;

            ad.CreatedBy = userName;
            _adService.Add(ad);
            return CreatedAtAction(nameof(GetById), new { id = ad.Id }, ad);
        }

        [HttpPut("{id}")]
        public IActionResult Update(Guid id, Ad updated)
        {
            var ad = _adService.GetById(id);
            if (ad == null)
                return NotFound(new { message = "Ad not found" });

            var userName = User.Identity.Name;
            if (ad.CreatedBy != userName)
                return StatusCode(403, new { message = "You are not allowed to edit this ad" });

            var validationResult = ValidateAd(updated);
            if (validationResult != null)
                return validationResult;

            updated.Id = id;
            updated.CreatedBy = ad.CreatedBy;
            _adService.Update(updated);
            return Ok(updated);
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            var ad = _adService.GetById(id);
            if (ad == null)
                return NotFound(new { message = "Ad not found" });

            var userName = User.Identity.Name;
            var user = _userService.GetUserByUsername(userName);

            if (ad.CreatedBy != userName && !user.IsAdmin)
                return StatusCode(403, new { message = "You are not allowed to delete this ad" });

            _adService.Delete(id);
            return Ok(new { message = "Ad deleted successfully" });
        }
    }
}
