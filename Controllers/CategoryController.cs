using AdsManagement.Models;
using AdsManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdsManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly CategoryService _categoryService;
        private readonly AdService _adService;

        public CategoryController(CategoryService categoryService, AdService adService)
        {
            _categoryService = categoryService;
            _adService = adService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var categories = _categoryService.GetAll();
            return Ok(categories);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Add([FromBody] Category category)
        {
            if (string.IsNullOrWhiteSpace(category.Name))
                return BadRequest(new { message = "Category name is required" });

            if (_categoryService.Exists(category.Name))
                return BadRequest(new { message = "Category already exists" });

            category.Id = Guid.NewGuid();
            _categoryService.Add(category);
            return Ok(category);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public IActionResult Update(Guid id, [FromBody] Category updated)
        {
            if (string.IsNullOrWhiteSpace(updated.Name))
                return BadRequest(new { message = "Category name is required" });

            var existingCategory = _categoryService.GetById(id);
            if (existingCategory == null)
                return NotFound(new { message = "Category not found" });

            if (_categoryService.Exists(updated.Name) && existingCategory.Name != updated.Name)
                return BadRequest(new { message = "Category name already exists" });

            existingCategory.Name = updated.Name;
            existingCategory.Color = updated.Color;
            _categoryService.Update(existingCategory);

            return Ok(existingCategory);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            var category = _categoryService.GetById(id);
            if (category == null)
                return NotFound(new { message = "Category not found" });

            if (_adService.ExistsCategory(category.Name))
                return BadRequest(new { message = "Cannot delete category with existing ads" });

            _categoryService.Delete(id);
            return Ok(new { message = "Category deleted successfully" });
        }
    }
}
