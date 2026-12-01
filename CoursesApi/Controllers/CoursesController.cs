using CoursesApi.Data;
using CoursesApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoursesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CoursesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Courses
        [HttpGet]
        public IActionResult get()
        {
            var courses = _context.Courses.ToList();
            if (courses.Count == 0)
                return NotFound();
            return Ok(courses);
        }

        // DELETE: api/Courses/5
        [HttpDelete("{id}")]
        public IActionResult deleteCourse(int id)
        {
            var course = _context.Courses.Find(id);
            if (course == null)
                return NotFound();

            _context.Courses.Remove(course);
            _context.SaveChanges();
            return Ok(_context.Courses.ToList());
        }

        // PUT: api/Courses/5
        [HttpPut("{id}")]
        public IActionResult put(int id, Course course)
        {
            if (id != course.ID)
                return BadRequest();

            var existing = _context.Courses.Find(id);
            if (existing == null)
                return NotFound();

            existing.Crs_name = course.Crs_name;
            existing.Crs_desc = course.Crs_desc;
            existing.Duration = course.Duration;
            _context.SaveChanges();
            return NoContent();
        }

        // POST: api/Courses
        [HttpPost]
        public IActionResult post(Course course)
        {
            if (course == null)
                return BadRequest();

            _context.Courses.Add(course);
            _context.SaveChanges();
            return StatusCode(201, course);
        }

        // GET: api/Courses/5
        [HttpGet("{id:int}")]
        public IActionResult getById(int id)
        {
            var course = _context.Courses.Find(id);
            if (course == null)
                return NotFound();
            return Ok(course);
        }

        // GET: api/Courses/name/SQL
        [HttpGet("name/{name}")]
        public IActionResult couseByName(string name)
        {
            var course = _context.Courses.FirstOrDefault(c => c.Crs_name == name);
            if (course == null)
                return NotFound();
            return Ok(course);
        }
    }
}