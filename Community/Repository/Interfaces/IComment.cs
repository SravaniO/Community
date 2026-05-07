using Community.Repository.Entities;

namespace Community.Repository.Interfaces
{
    public interface IComment
    {
        Comment CreateComment(Comment comment);
        List<Comment> GetCommentsByPostId(int postId);
        bool DeleteComment(int commentId);
        
        
    }
}
