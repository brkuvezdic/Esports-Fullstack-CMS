using Esports_CMS.Models;
using ESportsCMS.Data;
using Microsoft.AspNetCore.Mvc;

namespace ESportsCMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CollegeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CollegeController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/college
        [HttpGet]
        public IActionResult GetAll()
        {
            var colleges = _context.Colleges.ToList();
            return Ok(colleges);
        }

        // POST: api/college
        [HttpPost]
        public IActionResult AddCollege([FromBody] College college)
        {
            _context.Colleges.Add(college);
            _context.SaveChanges();
            return Ok(college);
        }
    }
}
