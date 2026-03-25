using Employee.API.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employee.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartMasterController : ControllerBase
    {
        private readonly EmployeeDbContext _context;
        public DepartMasterController(EmployeeDbContext context)
        {
            _context = context;
        }
        [HttpGet("GetAllDepartments")]
        public IActionResult GetAllDepartment()
        {
            var deptList = _context.Departments.ToList();
            return Ok(deptList);
        }
        [HttpPost("AddDepartment")]
        public async Task<IActionResult> AddDepartments([FromBody] Department dept)
        {
            if (await _context.Departments
                .AnyAsync(d => d.dapartName.ToLower() == dept.dapartName.ToLower()))
            {
                return BadRequest(new
                {
                    message = "Department name already exists."
                });
            }

            await _context.Departments.AddAsync(dept);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Department added successfully."
            });
        }

        [HttpPut("updatedepartments")]
        public IActionResult UpdateDepartment([FromBody] Department dept)
        {
            var existingDept = _context.Departments.Find(dept.departmentid);
            if (existingDept == null)
            {
                return NotFound("Department not found");
            }
            existingDept.dapartName = dept.dapartName;
            existingDept.isActive = dept.isActive;
            _context.SaveChanges();
            return Ok("department updated successfully");

        }
        [HttpDelete("deleteDepartment/{id}")]
        public IActionResult DeleteDeparment(int id)
        {
            var dept = _context.Departments.Find(id);
            if (dept == null)
            {
                return NotFound("Department not found");
            }
            _context.Departments.Remove(dept);
            _context.SaveChanges();
            return Ok("department deleted successfully");
        }
    }
}
