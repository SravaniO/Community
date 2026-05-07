using Community.Repository.Entities;
using Community.Repository.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Community.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategory _categoryRepo;

        public CategoryController(ICategory categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }

        [HttpGet]
        public ActionResult<List<Category>> GetAllCategories()
        {
            var categories = _categoryRepo.GetAllCategories();
            return Ok(categories);
        }

        [HttpGet("{id}")]
        public ActionResult<Category> GetCategoryById(int id)
        {

            var category = _categoryRepo.GetCategoryById(id);

            if (category == null)
            {
                return NotFound($"Category with ID {id} not found.");
            }


            if (id != category.CategoryId)
            {
                return BadRequest("Category ID mismatch.");
            }


            return Ok(category);
        }


        [HttpPost]
        [Route("/api/Add")]
        public ActionResult<Category> AddCategory(Category category)
        {
            var createdCategory = _categoryRepo.CreateCategory(category);
            return Ok("Category added successfully");


        }



        [HttpDelete("{categoryId}")]
        public ActionResult DeleteCategory(int categoryId)
        {
            if (categoryId <= 0)
            {
                return BadRequest("Invalid category ID.");
            }

            try
            {
                bool isDeleted = _categoryRepo.DeleteCategory(categoryId); 

                if (!isDeleted)
                {
                    return NotFound($"Category with ID {categoryId} not found.");
                }

                return Ok(new { Message = $"Category with ID {categoryId} deleted successfully." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting category: {ex.Message}");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }


    }
}
        
