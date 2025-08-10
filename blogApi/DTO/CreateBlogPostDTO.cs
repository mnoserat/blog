using System;

namespace blogApi.DTO;

public class CreateBlogPostDTO
{
    public string title { get; set; }
    public string description { get; set; }
    public string content { get; set; }
    public string featuredImageUrl { get; set; }
    public string urlHandle { get; set; }
    public DateTime publishedDate { get; set; }
    public string author { get; set; }
    public bool isVisible { get; set; }
}
