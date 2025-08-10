using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using blogApi.Repositories.Interface;
using blogApi.Models.Domain;
using blogApi.DTO;
namespace blogApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class blogPostsController : ControllerBase
    {
        private readonly IBlogPostRepository blogPostRepository;

        public blogPostsController(IBlogPostRepository blogPostRepository)
        {
            this.blogPostRepository = blogPostRepository;
        }

        [HttpPost]

        public async Task<IActionResult> createBlogPost(CreateBlogPostDTO req)
        {
            var newBlogPost = new BlogPost
            {
                title = req.title,
                description = req.description,
                featuredImageUrl = req.featuredImageUrl,
                content = req.content,
                author = req.author,
                publishedDate = req.publishedDate,
                urlHandle = req.urlHandle,
                isVisible = req.isVisible,

            };
            await blogPostRepository.creteBlogPost(newBlogPost);

            return Ok(newBlogPost);
        }

        [HttpGet]
        public async Task<IActionResult> getAllBlogPost( )
        {



            return Ok(await blogPostRepository.getAllBlogPostsAync());
        }
    }
}
