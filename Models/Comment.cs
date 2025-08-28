using System.ComponentModel.DataAnnotations;

namespace BlogApi.Models
{
    public class Comment
    {

        public int Id { get; set; }
        [Required]
        [MaxLength(500)]
        public string Text { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int PostId { get; set; }
        public Post?Post { get; set; }
    }
}
