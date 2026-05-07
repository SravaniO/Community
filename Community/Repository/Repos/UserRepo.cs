using Community.Repository.Entities;
using Community.Repository.Interfaces;
using Dapper;
using System.Data;

namespace Community.Repository.Repos
{
    public class UserRepo : IUser
    {
        private readonly ICommunityContext _context;

        public UserRepo(ICommunityContext context)
        {
            _context = context;
        }
        public User LoginUser(string username)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Username", username);


                var user = connection.QuerySingleOrDefault<User>(
                    "dbo.LoginUser",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                return (user);
            }
        }

        public User CreateUser(User user)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Username", user.Username);
                parameters.Add("@Password", user.Password);
                parameters.Add("@Email", user.Email);

                return connection.QuerySingleOrDefault<User>(
                    "dbo.CreateUser",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

            }
        }


        public User AuthenticateUser(string username, string password)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Username", username);
                parameters.Add("@Password", password);

                return connection.QuerySingleOrDefault<User>(
                    "dbo.AuthenticateUser",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
        }


        public List<User> GetAllUsers()
        {
            using (var connection = _context.CreateConnection())
            {

                return connection.Query<User>(
                    "dbo.GetAllUsers",
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public bool DeleteUser(int userId)
        {
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", userId);

                    int rowsAffected = connection.Execute(
                            "dbo.DeleteUser",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    Console.WriteLine($"Rows affected: {rowsAffected}");
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in DeleteUser repository: {ex.Message}");
                throw; 
            }
        }

        public User UpdateUser(int userId, User user)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", userId);

                parameters.Add("@UserName", user.Username);
                parameters.Add("@Email", user.Email);
                parameters.Add("@PassWord", user.Password);

                return connection.QuerySingleOrDefault<User>(
                    "dbo.UpdateUser",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }

        }
    }
}
