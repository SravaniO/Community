using Community.Repository.Entities;
using Community.Repository.Interfaces;
using Community.Repository.Repos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Community.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogPostController : ControllerBase
    {
        private readonly IBlogPost _BlogPostRepo;

        public BlogPostController(IBlogPost BlogPostRepo)
        {
            _BlogPostRepo = BlogPostRepo;
        }
        [HttpGet]
        public ActionResult<List<BlogPost>> GetAllBlogPosts()
        {
            return Ok(_BlogPostRepo.GetAllBlogPosts());

        }

        [HttpGet("PostId")]
        public ActionResult<BlogPost> GetBlogPostById(int id)
        {


            var blogPost = _BlogPostRepo.GetBlogPostById(id);

            if (blogPost == null)
            {
                return NotFound($"BlogPost with ID {id} not found.");
            }


            return Ok(blogPost);

        }

        [HttpPost("Add")]
        public ActionResult<BlogPost> CreateBlogPost(BlogPost post)
        {
            var createdPost = _BlogPostRepo.CreateBlogPost(post);
            return Ok ("Blogpost added successfully");
              
        }

        [HttpPut("Update")]
        public ActionResult<BlogPost> UpdateBlogPost(int id, BlogPost post)
        {

            if (id != post.UserId)
            {
                return BadRequest("ID mismatch.");
            }
            var updatedBlogPost = _BlogPostRepo.UpdateBlogPost(id,post);


            if (updatedBlogPost == null)
            {
                return NotFound("ID Notfound");
            }
            else
            {
                return Ok("Updated BlogPost successfully");
            }
        }

        [HttpDelete("Delete/PostId")]
        public ActionResult DeleteBlogPost(int id)
        {
            try
            {
                bool success = _BlogPostRepo.DeleteBlogpost(id);

                if (!success)
                {
                    return NotFound($"Blog post with ID {id} not found.");
                }

                return Ok(new { Message = "Deleted successfully", PostId = id });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting blog post: {ex.Message}");

                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpGet("search")]
        public ActionResult<List<BlogPost>> SearchBlogPosts([FromQuery] string keyword)
        {
            return Ok(_BlogPostRepo.SearchBlogsPosts(keyword));
        }
    }
}

