using System;
using blogApi.DTO;
using blogApi.Models.Domain;

namespace blogApi.Repositories.Interface;

public interface ICategoryRepository
{
    Task<Category> createCategoryAsync(Category category);
    Task<IEnumerable<Category>> getAllCategoryAsync();
    Task<Category> getACategoryAsync(Guid id);
    Task<Category> updateCategoryAsync(Category newcategory);
    Task<Category> deleteCategoryAsync(Guid id);
}
