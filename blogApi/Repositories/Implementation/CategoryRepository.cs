using System;
using blogApi.Data;
using blogApi.DTO;
using blogApi.Models.Domain;
using blogApi.Repositories.Interface;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace blogApi.Repositories.Implementation;

public class CategoryRepository : ICategoryRepository
{
    private readonly ApplicationDbContext dbContext;

    public CategoryRepository(ApplicationDbContext dbContext)
    {
        this.dbContext = dbContext;
    }




    public async Task<Category> createCategoryAsync(Category category)
    {
        await dbContext.AddAsync(category);
        await dbContext.SaveChangesAsync();

        return category;

    }


    public async Task<IEnumerable<Category>> getAllCategoryAsync()
    {

        return await dbContext.categories.ToListAsync();
    }



    public async Task<Category> getACategoryAsync(Guid id)
    {
        return await dbContext.categories.FirstOrDefaultAsync(p => p.ID == id);
    }

    public async Task<Category> updateCategoryAsync(Category newCategory)
    {

        var currentCategory = await getACategoryAsync(newCategory.ID);

        if (currentCategory is null) return null;

        dbContext.Entry(currentCategory).CurrentValues.SetValues(newCategory);

        await dbContext.SaveChangesAsync();

        return newCategory;


    }

    public async Task<Category> deleteCategoryAsync(Guid id)
    {
        var currentCategory = await dbContext.categories.FirstOrDefaultAsync(p => p.ID == id);
        if (currentCategory == null) return null;
        dbContext.categories.Remove(currentCategory);
        await dbContext.SaveChangesAsync();
        return currentCategory;
    }
}
