using ApplicationLayer.DTOs.EmployeeDTOs;
using ApplicationLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JWT_Authentication_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeService service;
        public EmployeeController(EmployeeService service)
        {
            this.service = service;
        }
        [HttpPost]
        [Authorize(Roles = "admin-add")]
        public IActionResult AddEmployee(AddEmployee employee)
        {
            service.AddEmployee(employee);
            return Ok("Added");
        }
        [HttpGet]
        [Authorize(Roles = "admin-add,admin-delete")]
        public IActionResult GetAllEmployees()
        {
            try
            {
                var employees = service.listEmployees();
                return Ok(employees);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        [HttpDelete]
        [Authorize(Roles = "admin-delete")]
        public IActionResult DeleteEmployee(int id)
        {
            try
            {
                service.DeleteEmployee(id);
                return Ok("Deleted");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
