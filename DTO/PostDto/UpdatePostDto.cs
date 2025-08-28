namespace BlogApi.DTO.PostDto
{
    public class UpdatePostDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";

        public string Content { get; set; } = "";
    }
}
