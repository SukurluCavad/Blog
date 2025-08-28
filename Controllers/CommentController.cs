using BlogApi.DAL;
using BlogApi.DTO.CommentDto;
using BlogApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CommentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]

        public async Task<IActionResult> GetComment()
        {
            var comment = await _context.Comments.ToListAsync();
            return  Ok(comment);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetComment(int id)
        {
            var result = await _context.Comments.FindAsync(id);
            if(result is null)
                return NotFound("Belə bir id-li comment mövcud deyil");


            var comment = new ResultCommentDto
            {
                Id = result.Id,
                Text = result.Text,
                PostId = result.PostId,
                CreatedAt = result.CreatedAt.ToString("dd-MM-yyyy")

            };
            return Ok(result);
        }

        [HttpPost]

        public async Task<IActionResult> CreateComment(CreateCommentDto commentdto)
        {


            var comment = new Comment
            {
                Text = commentdto.Text,
                PostId= commentdto.PostId
               
            };
             _context.Comments.Add(comment);
            await _context.SaveChangesAsync();


            return CreatedAtAction(nameof(GetComment), new {id=comment.Id},comment);
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateComment(int id,UpdateCommentDto commentdto)
        {
            if (id != commentdto.Id)
                return BadRequest("Yenidən cəhd edin,nəsə səhvlik baş verdi");

            var cmt=await _context.Comments.FindAsync(id);

            if (cmt is null)
                return NotFound("Belə bir id-li comment mövcud deyil");

            cmt.Text= commentdto.Text;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteComment(int id)
        {
            var comment = await _context.Comments.FindAsync(id);

            if(comment is null)
            {
                return NotFound("Belə comment mövcud deyil");
            }

            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
