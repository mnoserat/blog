using System;
using blogApi.Data;
using blogApi.Models.Domain;
using blogApi.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace blogApi.Repositories.Implementation;

public class BlogPostRepository : IBlogPostRepository
{
    private readonly ApplicationDbContext dbContext;

    public BlogPostRepository(ApplicationDbContext dbContext)
    {
        this.dbContext = dbContext;
    }
    public async Task<BlogPost> creteBlogPost(BlogPost blogPost)
    {

        await dbContext.AddAsync(blogPost);
        await dbContext.SaveChangesAsync();

        return blogPost;

    }

    public async Task<IEnumerable<BlogPost>> getAllBlogPostsAync()
    {
    return  await dbContext.blogPosts.ToListAsync();
    }
    }
