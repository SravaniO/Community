using Community.Repository.Entities;
using Community.Repository.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Community.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly IComment _commentRepo;

        public CommentController(IComment commentRepo)
        {
            _commentRepo = commentRepo;
        }

        [HttpGet("{postId}")]
        public ActionResult<List<Comment>> GetCommentsForPost(int postId)
        {
            return Ok(_commentRepo.GetCommentsByPostId(postId));
        }

        [HttpPost]
        public ActionResult<Comment> AddComment(Comment comment)
        {
            var addedComment = _commentRepo.CreateComment(comment);

            if (addedComment == null)
            {
                return BadRequest("Failed to create the comment.");
            }

            return Ok("Comment added successfully");
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteComment(int id)
        {
            var success = _commentRepo.DeleteComment(id);
            if (!success)
                return NotFound();

            return NoContent();
        }
    }
}
