using Community.Repository.Entities;

namespace Community.Repository.Interfaces
{
    public interface IUser
    {
        public User CreateUser(User user);
        public User LoginUser(string username);
        public List<User> GetAllUsers();
        public bool DeleteUser(int userId);
        public User UpdateUser(int userId,User user);
      
        
    }
}
