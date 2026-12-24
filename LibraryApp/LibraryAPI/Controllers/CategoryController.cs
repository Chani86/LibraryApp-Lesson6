using Microsoft.AspNetCore.Mvc;
using LibraryBL;
using LibraryEntities;

namespace LibraryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly CategoryBL _bl = new();

        [HttpGet]
        public ActionResult<List<Category>> Get()
        {
            return Ok(_bl.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<Category> GetById(int id)
        {
            var category = _bl.GetById(id);
            if (category == null)
                return NotFound();
            return Ok(category);
        }

        [HttpPost]
        public IActionResult CreateNew([FromBody] Category category)
        {
            _bl.AddNew(category);
            return Ok(category);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Category category)
        {
            category.CategoryId = id;
            _bl.Update(category);
            return Ok(category);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _bl.Delete(id);
            return Ok();
        }
    }
}