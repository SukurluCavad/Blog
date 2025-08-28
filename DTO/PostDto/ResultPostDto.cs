using BlogApi.DTO.CommentDto;

namespace BlogApi.DTO.PostDto
{
    public class ResultPostDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        public string CreatedAt { get; set; } = string.Empty;

        public ICollection<ResultCommentDto> Comments { get; set; }= new List<ResultCommentDto>();
    }
}
