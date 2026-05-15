using ApplicationLayer.DTOs.EmployeeDTOs;
using ApplicationLayer.Interfaces;
using DomainLayer.Model;
using InfrastructureLayer.Data;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLayer.Repository
{
    public class EmployeeRepository : IEmployee
    {
        private readonly AppDbContext _context;
        public EmployeeRepository(AppDbContext context)
        {
            this._context = context;
        }
        public Task AddEmployee(AddEmployee data)
        {
            var employee = data.Adapt<Employee>();
            _context.Employees.Add(employee);
            _context.SaveChanges();
            return Task.CompletedTask;
        }

        public Task DeleteEmployee(int id)
        {
            var employee = _context.Employees.FirstOrDefault(x=>x.Id == id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                _context.SaveChanges();
                return Task.CompletedTask;
            }
            throw new Exception("Not Found");

        }

        public List<listEmployees> listEmployees()
        {
            var List = _context.Employees.ToList();
            var listEmployees = List.Adapt<List<listEmployees>>();
            return listEmployees;
        }
    }
}
