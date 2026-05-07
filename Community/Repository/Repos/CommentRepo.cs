using Community.Repository.Entities;
using Community.Repository.Interfaces;
using Dapper;
using System.Data;

namespace Community.Repository.Repos
{
    public class CommentRepo : IComment
    {
        private readonly ICommunityContext _context;

        public CommentRepo(ICommunityContext context)
        {
            _context = context;
        }

        

        public Comment CreateComment(Comment comment)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@PostId", comment.PostId);
                parameters.Add("@UserId", comment.UserId);
                parameters.Add("@Text", comment.Text);

                return connection.QuerySingleOrDefault<Comment>(
                    "dbo.CreateComment",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
        }

        public List<Comment> GetCommentsByPostId(int postId)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@PostId", postId);

                return connection.Query<Comment>(
                    "dbo.GetCommentsByPostId",
                    parameters,
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }
        public bool DeleteComment(int commentId)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CommentId", commentId);

                var result = connection.Execute(
                    "dbo.DeleteComment",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                return result > 0;
            }
        }

       
    }
}
