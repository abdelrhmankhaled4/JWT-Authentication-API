using ApplicationLayer.DTOs.EmployeeDTOs;
using ApplicationLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Services
{
    public class EmployeeService
    {
        private readonly IEmployee employee;
        public EmployeeService(IEmployee employee)
        {
            this.employee = employee;
        }
        public Task AddEmployee(AddEmployee data)
        {
            return employee.AddEmployee(data);
        }
        public Task DeleteEmployee(int id)
        {
            return employee.DeleteEmployee(id);
        }
        public List<listEmployees> listEmployees()
        {
            return employee.listEmployees();
        }
    }
}
