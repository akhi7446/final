using EmployeeApi.Data;
using EmployeeApi.Models;
using EmployeeApi.Services;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace TestProject
{
    public class EmpServiceTests
    {
        private EmpService _service;
        private EmployeeDbContext _context;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<EmployeeDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new EmployeeDbContext(options);
            _service = new EmpService(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context?.Dispose();
        }

        [Test]
        public async Task AddEmployee_ShouldAddEmployee()
        {
            var emp = new Employee { Name = "Test", Address = "City", Salary = 1000m };
            var result = await _service.AddEmployeeAsync(emp);

            Assert.AreEqual("Test", result.Name);
            Assert.AreEqual(1000m, result.Salary);
            Assert.AreEqual(1, _context.Employees.Count());
        }

        [Test]
        public async Task GetEmployees_ShouldReturnList()
        {
            await _service.AddEmployeeAsync(new Employee { Name = "Aakash", Address = "Hyderabad", Salary = 50000m });

            var result = await _service.GetEmployeesAsync();

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Aakash", result.First().Name);
        }
    }
}
