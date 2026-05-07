using Community.Repository.Entities;
using Community.Repository.Interfaces;
using Community.Repository.Repos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;

namespace Community.Controllers
{
    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }


    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUser _userRepo;
       

        public UserController(IUser userRepo)
        {
            _userRepo = userRepo;
        }

        [HttpGet]
        public ActionResult<List<User>> GetAllUsers()
        {
            return Ok(_userRepo.GetAllUsers());

        }

        [HttpPost]
        [Route("/api/login")]
        public ActionResult<User> LoginUser(LoginRequest loginRequest)
        {

            var user = _userRepo.LoginUser(loginRequest.Username);

            if (user == null)
            {
                return Unauthorized("Invalid username or password");
            }


            if (user.Password != loginRequest.Password)
            {
                return Unauthorized("Invalid username or password");
            }

            return Ok("Login successful");
        }


        [HttpPost]
        [Route("/api/register")]
        public ActionResult<User> RegisterUser(User user)
        {
            if (user == null)
            {

                return BadRequest();
            }
            else
            {
                _userRepo.CreateUser(user);
            }
            return Ok(user);
        }

        [HttpPut]
        [Route("/api/Update")]
        public ActionResult<User> UpdateUser(int userId,User user)
        {
            if (userId != user.UserId)
            {
                return BadRequest("ID mismatch.");
            }
            var updatedUser = _userRepo.UpdateUser(userId, user);


            if (updatedUser == null)
            {
                return NotFound("UserID Notfound");
            }
            else
            {
                return Ok("Updated User successfully");
            }

        }
        
        [HttpDelete]
        [Route("api/Delete/UserId")]
        public ActionResult DeleteUser(int id)
        {
            try
            {
                bool success = _userRepo.DeleteUser(id);

                if (!success)
                {
                    return NotFound($"User with ID {id} not found.");
                }

                return Ok(new { Message = "Deleted successfully", UserId = id });
            }
            catch (Exception ex)
            {
               
                Console.WriteLine($"Error deleting user with ID {id}: {ex.Message}");

                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

    }
}
















