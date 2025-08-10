using System;
using blogApi.Models.Domain;

namespace blogApi.Repositories.Interface;

public interface IBlogPostRepository
{
    Task<BlogPost> creteBlogPost(BlogPost blogPost);
    Task<IEnumerable<BlogPost>> getAllBlogPostsAync();
}
