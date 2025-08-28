using BlogApi.DTO.PostDto;

namespace BlogApi.DTO.CommentDto
{
    public class ResultCommentDto
    {
        public int Id { get; set; }

        public string Text { get; set; } = "";
        public string CreatedAt { get; set; } = "";

        public int PostId { get; set; }


       
    }
}
