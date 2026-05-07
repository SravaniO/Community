using Community.Repository.Entities;
using Community.Repository.Interfaces;
using Dapper;
using System.Data;

namespace Community.Repository.Repos
{
    public class BlogpostRepo : IBlogPost
    {
        private readonly ICommunityContext _context;

        public BlogpostRepo(ICommunityContext context)
        {
            _context = context;
        }

        public BlogPost CreateBlogPost(BlogPost post)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", post.UserId);
                parameters.Add("@Title", post.Title);
                parameters.Add("@Content", post.Content);
                parameters.Add("@CategoryId", post.CategoryId);

                return connection.QuerySingleOrDefault<BlogPost>(
                    "dbo.CreateBlogPost",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
        }

        public List<BlogPost> GetAllBlogPosts()
        {
            using (var connection = _context.CreateConnection())
            {
                return connection.Query<BlogPost>(
                    "dbo.GetAllBlogPosts",
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public BlogPost GetBlogPostById(int postId)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@PostId", postId);

                return connection.QuerySingleOrDefault<BlogPost>(
                    "dbo.GetBlogPostById",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
        }

        public List<BlogPost> SearchBlogsPosts(string keyword)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@SearchTerm", keyword);

                return connection.Query<BlogPost>(
                    "dbo.GetBlogPostsBySearch",
                    parameters,
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public bool DeleteBlogpost(int postId)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@PostId", postId);

                int rowsAffected = connection.Execute(
                    "dbo.DeleteBlogPost",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return rowsAffected > 0;
            }
        }
        public BlogPost UpdateBlogPost(int userId, BlogPost post)
        {
             using (var connection = _context.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", userId);

                parameters.Add("@PostId", post.PostId);
                parameters.Add("@Title", post.Title);
                parameters.Add("@Content", post.Content);
                parameters.Add("@CategoryId", post.CategoryId);

                return connection.QuerySingleOrDefault<BlogPost>(
                    "dbo.UpdateBlogPost",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
        }
              
    }
}

