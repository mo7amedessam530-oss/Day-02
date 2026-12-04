using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using Day_02.Data;
using Day_02.Models;
using Day_02.DTOs;

namespace Day_02.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DepartmentsController(
            ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpPost]
        public async Task<IActionResult> CreateDepartment(
            Department department)
        {
            _context.Departments.Add(department);

            await _context.SaveChangesAsync();

            return Ok(department);
        }


        

        [HttpGet("WithSerialization")]
        public async Task<IActionResult> GetDepartmentsWithSerialization()
        {
            var departments = await _context.Departments
                .Include(d => d.Courses)
                .ToListAsync();

            return Ok(departments);
        }


        

        [HttpGet("WithDTO")]
        public async Task<IActionResult> GetDepartmentsWithDTO()
        {
            var departments = await _context.Departments

                .Select(d => new DepartmentCourseCountDto
                {
                    DepartmentName = d.Name,

                    NumberOfCourses = d.Courses.Count()
                })

                .ToListAsync();

            return Ok(departments);
        }
    }
}
