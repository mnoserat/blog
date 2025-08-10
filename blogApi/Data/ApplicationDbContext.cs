using System;
using blogApi.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace blogApi.Data;

public class ApplicationDbContext : DbContext
{


    public ApplicationDbContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
    {

    }
    public DbSet<BlogPost> blogPosts { get; set; }
    public DbSet<Category> categories { get; set; }
}
