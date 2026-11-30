using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private static readonly List<Employee> employees = new()
        {
            new Employee
            {
                Id = 1,
                Name = "Yusha",
                Designation = "Student",
                Salary = 100000000
            },
            new Employee
            {
                Id = 2,
                Name = "Abdus",
                Designation = "Student",
                Salary = 2999999
            }
        };
        [HttpGet]
        public ActionResult<List<Employee>> GetEmployees()
        {
            return Ok (employees);
        }
        [HttpGet("id")]
        public ActionResult<List<Employee>> GetEmployees(int id)
        {
            var employee =employees.FirstOrDefault(t=>t.Id ==id);
            if (employee == null)
            {
                return NotFound("Error not found ");
            }
            return Ok(employee);
        }
        
    }
    }