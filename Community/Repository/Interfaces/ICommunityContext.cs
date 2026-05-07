using System.Data;

namespace Community.Repository.Interfaces
{
    public interface ICommunityContext
    {
        IDbConnection CreateConnection();
    }
}
