using Employee.API.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace Employee.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeMasterController : ControllerBase
    {
        private readonly EmployeeDbContext _context;

        public EmployeMasterController(EmployeeDbContext context)
        {
            _context = context;
        }

        // ================= CREATE =================

        [HttpPost]
        public async Task<IActionResult> CreateEmployee([FromBody] EmployeeModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // Check Unique Email
                if (await _context.Employees.AnyAsync(e => e.email == model.email))
                    return BadRequest("Email already exists.");

                // Check Unique Contact
                if (await _context.Employees.AnyAsync(e => e.contact == model.contact))
                    return BadRequest("Contact number already exists.");

                model.createdDate = DateTime.Now;
                model.modifiedDate = DateTime.Now;

                await _context.Employees.AddAsync(model);
                await _context.SaveChangesAsync();

                return Ok("Employee created successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // ================= GET ALL =================

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            try
            {
                var data = await _context.Employees.ToListAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // ================= GET BY ID =================

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployee(int id)
        {
            try
            {
                var emp = await _context.Employees.FindAsync(id);

                if (emp == null)
                    return NotFound("Employee not found.");

                return Ok(emp);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // ================= UPDATE =================

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] EmployeeModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var emp = await _context.Employees.FindAsync(id);

                if (emp == null)
                    return NotFound("Employee not found.");

                // Unique check (excluding same record)
                if (await _context.Employees
                    .AnyAsync(e => e.email == model.email && e.employeeId != id))
                    return BadRequest("Email already exists.");

                if (await _context.Employees
                    .AnyAsync(e => e.contact == model.contact && e.employeeId != id))
                    return BadRequest("Contact already exists.");

                emp.name = model.name;
                emp.contact = model.contact;
                emp.email = model.email;
                emp.city = model.city;
                emp.state = model.state;
                emp.pincode = model.pincode;
                emp.altcontactNo = model.altcontactNo;
                emp.address = model.address;
                emp.designationId = model.designationId;
                emp.modifiedDate = DateTime.Now;

                await _context.SaveChangesAsync();

                return Ok("Employee updated successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // ================= DELETE =================

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            try
            {
                var emp = await _context.Employees.FindAsync(id);

                if (emp == null)
                    return NotFound("Employee not found.");

                _context.Employees.Remove(emp);
                await _context.SaveChangesAsync();

                return Ok("Employee deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // ================= FILTER + SORT + PAGINATION =================

        [HttpGet("search")]
        public async Task<IActionResult> GetEmployees(
            string? search,
            string? sortBy = "name",
            bool isAsc = true,
            int pageNumber = 1,
            int pageSize = 5)
        {
            try
            {
                var query = _context.Employees.AsQueryable();

                // Filtering
                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(e =>
                        e.name.Contains(search) ||
                        e.email.Contains(search) ||
                        e.city.Contains(search));
                }

                // Sorting
                query = sortBy.ToLower() switch
                {
                    "email" => isAsc ? query.OrderBy(e => e.email) : query.OrderByDescending(e => e.email),
                    "city" => isAsc ? query.OrderBy(e => e.city) : query.OrderByDescending(e => e.city),
                    _ => isAsc ? query.OrderBy(e => e.name) : query.OrderByDescending(e => e.name)
                };

                // Pagination
                var totalRecords = await query.CountAsync();

                var data = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return Ok(new
                {
                    TotalRecords = totalRecords,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    Data = data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

        }
         [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto model)
    {
            var user = await _context.Employees
                .FirstOrDefaultAsync(x =>
                    x.email == model.email &&
                    x.contact == model.contactno);
            

        if (user == null)
        {
            return Unauthorized(new { message = "Invalid credentials" });
        }

        return Ok(new
        {
            message = "Login successful",
            userId = user.employeeId,
            name = user.name
        });
    }
    }
}
