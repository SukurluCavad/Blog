using BlogApi.DAL;
using BlogApi.DTO.CommentDto;
using BlogApi.DTO.PostDto;
using BlogApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostController : ControllerBase
    {

        private readonly AppDbContext _context;

        public PostController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]

        public async Task<IActionResult> GetPost()
        {
            var post = await _context.Posts.ToListAsync();
            return Ok(post);
        }

        

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPost(int id)
        {
            var post = await _context.Posts
                .Include(p => p.Comments)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (post == null) return NotFound();

            var result = new ResultPostDto
            {
                Id = post.Id,
                Title = post.Title,
                Content = post.Content,
                CreatedAt = post.CreatedAt.ToString("dd-MM-yyyy"),
                Comments = post.Comments.Select(c => new ResultCommentDto
                {
                    Id = c.Id,
                    Text = c.Text,
                    CreatedAt = c.CreatedAt.ToString("dd-MM-yyyy"),
                    PostId = c.PostId
                }).ToList()
            };

            return Ok(result);
        }


        [HttpPost]
        public async Task<IActionResult> CreatePost(CreatePostDto postdto)
        {

            var post = new Post
            {
                Title = postdto.Title,
                Content = postdto.Content,
            };
             await  _context.AddAsync(post);
            await _context.SaveChangesAsync();


            return CreatedAtAction(nameof(GetPost), new {id=post.Id},post);
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdatePost(int id, UpdatePostDto postdto)
        {
            if (id != postdto.Id)
                return BadRequest("Yenidən cəhd edin,nəsə səhvlik baş verdi");

            var pst = await _context.Posts.FindAsync(id);
            if (pst is null)
                return NotFound("Belə bir id-li post mövcud deyil");

            pst.Title = postdto.Title;
            pst.Content= postdto.Content;

            await _context.SaveChangesAsync();

            return NoContent();


        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeletePost(int id)
        {
            var pst = await _context.Posts.FindAsync(id);
            if(pst is null)
                return NotFound();
            _context.Posts.Remove(pst);
            await _context.SaveChangesAsync();
            return NoContent() ;
        }
    }
}
