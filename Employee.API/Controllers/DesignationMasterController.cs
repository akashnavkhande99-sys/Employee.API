using Employee.API.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DesignationMasterController : ControllerBase
    {
        private readonly EmployeeDbContext _context;

        public DesignationMasterController(EmployeeDbContext context)
        {
            _context = context;
        }

        // =======================
        // GET ALL
        // =======================
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var data = _context.Set<Designation>().ToList();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // =======================
        // GET BY ID
        // =======================
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var designation = _context.Set<Designation>().Find(id);

                if (designation == null)
                    return NotFound("Designation not found");

                return Ok(designation);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // =======================
        // FILTER (By DepartmentId)
        // =======================
        [HttpGet("ByDepartment/{departmentId}")]
        public IActionResult GetByDepartment(int departmentId)
        {
            try
            {
                var data = _context.Set<Designation>()
                                   .Where(d => d.departmentid == departmentId)
                                   .ToList();

                if (!data.Any())
                    return NotFound("No designations found for this department");

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // =======================
        // CREATE
        // =======================
        [HttpPost]
        public IActionResult Create([FromBody] Designation model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                _context.Set<Designation>().Add(model);
                _context.SaveChanges();

                return Ok("Designation created successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // =======================
        // UPDATE
        // =======================
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Designation model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var existing = _context.Set<Designation>().Find(id);

                if (existing == null)
                    return NotFound("Designation not found");

                existing.departmentid = model.departmentid;
                existing.designationName = model.designationName;

                _context.SaveChanges();

                return Ok("Designation updated successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // =======================
        // DELETE
        // =======================
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var designation = _context.Set<Designation>().Find(id);

                if (designation == null)
                    return NotFound("Designation not found");

                _context.Set<Designation>().Remove(designation);
                _context.SaveChanges();

                return Ok("Designation deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
