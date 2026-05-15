using ApplicationLayer.DTOs.EmployeeDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Interfaces
{
    public interface IEmployee
    {
        public Task AddEmployee(AddEmployee data);
        public Task DeleteEmployee(int id);
        public List<listEmployees> listEmployees();
    }
}
