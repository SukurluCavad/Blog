using BlogApi.Models;
using System.ComponentModel.DataAnnotations;

namespace BlogApi.DTO.PostDto
{
    public class CreatePostDto
    {

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = "";
        [Required]
        public string Content { get; set; } = "";

       
    }
}
