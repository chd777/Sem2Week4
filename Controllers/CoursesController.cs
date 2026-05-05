using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sem2Week4.Data;
using Sem2Week4.Data.Entities;
namespace Sem2Week4.Controllers
    
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private AppDbContext dbContext;
        public CoursesController(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        [HttpPost]
        public ActionResult AddCourse(Course course)
        {

            dbContext.Courses.Add(course);
            dbContext.SaveChanges();
            return Ok("Successfully inserted!");
        }

        [HttpGet]
        public async Task<ActionResult> GetAllCourse()
        {

            var allCourses = await dbContext.Courses.ToListAsync();
            return Ok(allCourses);

        }

        [HttpGet("modules")]
        public async Task<ActionResult> GetAllCourseWithModules()
        {

            var allCourses = await dbContext.Courses.Select(
                c => new { c.Id, c.Name, c.DurationYears, c.Modules }
                ).ToListAsync();
            return Ok(allCourses);

        }


        [HttpGet("{id:int}/modules")]
        public async Task<ActionResult> GetCoursesModules(int id)
        {
            var courseById = await dbContext.Courses.Where(c => c.Id == id).Select(
                c => new { c.Id, c.Name,ModuleCount = c.Modules.Count, c.Modules }).ToListAsync();
            return Ok(courseById);
                

        }
        
        
    }
}
