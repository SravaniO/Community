using Community.Repository.Entities;

namespace Community.Repository.Interfaces
{
    public interface IBlogPost
    {
        public BlogPost CreateBlogPost(BlogPost post);

        public List<BlogPost> GetAllBlogPosts();
        public BlogPost GetBlogPostById(int postid);
        public List<BlogPost> SearchBlogsPosts(string Keyword);
        public bool DeleteBlogpost(int postid);
        public BlogPost UpdateBlogPost(int userid, BlogPost post);
       
       
    }
}
