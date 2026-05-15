using DomainLayer.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLayer.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() { } 
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Employee> Employees { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(
                    new User
                    {
                        Id = 1,
                        Username = "admin",
                        Password = "123456",
                        Role = "admin-add"
                    },
                    new User
                    {
                        Id = 2,
                        Username = "deleteAdmin",
                        Password = "123456",
                        Role = "admin-delete"
                    },
                    new User
                    {
                        Id = 3,
                        Username = "addAdmin",
                        Password = "123456",
                        Role = "admin-add"
                    }
               );
            modelBuilder.Entity<Employee>().HasData(
                new Employee
                {
                    Id = 1,
                    Name = "Ahmed Khaled",
                    Email = "ahmed@gmail.com",
                    Phone = "01011111111",
                    Address = "Cairo",
                    Salary = 12000,
                    Age = 24,
                    Department = "IT"
                },
                new Employee
                {
                    Id = 2,
                    Name = "Mohamed Ali",
                    Email = "mohamed@gmail.com",
                    Phone = "01022222222",
                    Address = "Giza",
                    Salary = 10000,
                    Age = 26,
                    Department = "HR"
                },
                new Employee
                {
                    Id = 3,
                    Name = "Sara Hassan",
                    Email = "sara@gmail.com",
                    Phone = "01033333333",
                    Address = "Alexandria",
                    Salary = 15000,
                    Age = 23,
                    Department = "Marketing"
                },
                new Employee
                {
                    Id = 4,
                    Name = "Mona Adel",
                    Email = "mona@gmail.com",
                    Phone = "01044444444",
                    Address = "Mansoura",
                    Salary = 11000,
                    Age = 27,
                    Department = "Sales"
                },
                new Employee
                {
                    Id = 5,
                    Name = "Omar Samy",
                    Email = "omar@gmail.com",
                    Phone = "01055555555",
                    Address = "Tanta",
                    Salary = 13000,
                    Age = 25,
                    Department = "Finance"
                }
            );
        }
    }
}
