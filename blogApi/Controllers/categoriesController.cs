using blogApi.Data;
// data
using blogApi.DTO;
using blogApi.Models.Domain;
using blogApi.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace blogApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]







    public class categoriesController : ControllerBase
    {
        private readonly ICategoryRepository IcategoryRepository;
        public categoriesController(ICategoryRepository IcategoryRepository)
        {
            this.IcategoryRepository = IcategoryRepository;
        }

        [HttpPost]
        public async Task<IActionResult> createCategory(CategoryDTO req)
        {
            Category newCategory = new Category
            {
                name = req.name,
                urlHandle = req.urlHandle
            };
            await IcategoryRepository.createCategoryAsync(newCategory);
            return Ok(newCategory);

        }
        [HttpGet]
        public async Task<IActionResult> getALlCategory()
        {

            return Ok(await IcategoryRepository.getAllCategoryAsync());

        }
        [HttpGet("{id:Guid}")]
        public async Task<IActionResult> getCategory([FromRoute] Guid id)
        {

            var res = await IcategoryRepository.getACategoryAsync(id);
            if (res == null)
            {
                return NotFound();
            }
            return Ok(res);
        }
        [HttpPut("{id:Guid}")]
        public async Task<IActionResult> updateCategory([FromRoute] Guid id, [FromBody] CategoryDTO req)
        {
            var newCategory = new Category
            {
                ID = id,
                name = req.name,
                urlHandle = req.urlHandle
            };
            newCategory = await IcategoryRepository.updateCategoryAsync(newCategory);

            if (newCategory is null) return NotFound();

            return Ok(req);

        }


        [HttpDelete("{id:Guid}")]
        public async Task<IActionResult> deleteCategory([FromRoute] Guid id)
        {

          var res=await IcategoryRepository.deleteCategoryAsync(id);

          if(res==null)   return NotFound();

          return NoContent();
          
        }



    }
}
