using Ado_0001.Model;
using Ado_0001.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ado_0001.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _repo;

        public EmployeeController(IEmployeeRepository repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var employees = _repo.GetAll();
            return Ok(employees);
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var emp = _repo.GetById(id);
            if (emp == null)
            {
                return NotFound();
            }
            return Ok(emp);
        }
        [HttpPost]
        public IActionResult Add(Employee employee)
        {
            if (employee == null)
            {
                return BadRequest();
            }
            _repo.Add(employee);
            return Ok();
        }
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, Employee employee)
        {
            if (employee == null)
            {
                return BadRequest();
            }
            employee.EmpID = id;
            _repo.Update(employee);
            return Ok();
        }
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var delete= _repo.GetById(id);
            if(delete == null)
            {
                return NotFound();
            }
            _repo.Delete(id);
            return Ok();
        }
    }
}
