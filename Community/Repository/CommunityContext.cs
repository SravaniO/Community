using Community.Repository.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Community.Repository
{
    public class CommunityContext : ICommunityContext
    {
        private readonly string _connString = "Data Source=localhost;Initial Catalog=Community;" +
            "Integrated Security=SSPI; TrustServerCertificate=True;";

        public IDbConnection CreateConnection()
        {
            return new SqlConnection(_connString);
        }
    }
}
