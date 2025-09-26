using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcPracticeDay02.Models;

namespace MvcPracticeDay02.Controllers
{
    [Route("student")]
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /student/ShowAll
        [HttpGet("ShowAll")]
        public async Task<IActionResult> ShowAll()
        {
            var students = await _context.Students
                .Include(s => s.Department)  
                .ToListAsync();

            return View(students);
        }

        // GET: /student/ShowDetails?id=3
        [HttpGet("ShowDetails")]
        public async Task<IActionResult> ShowDetails(int? id)
        {
            if (id == null) return BadRequest();

            var student = await _context.Students
                .Include(s => s.Department)
                .Include(s => s.StuCrsRes)
                    .ThenInclude(sc => sc.Course)
                .FirstOrDefaultAsync(s => s.Id == id.Value);

            if (student == null) return NotFound();

            return View(student);
        }
    }
}
