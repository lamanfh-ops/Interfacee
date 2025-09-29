using ConsoleApp2;
using ConsoleApp4;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{

    internal class EmployeeService : IEmployeService
    {
        private Employee[] employees;

        public EmployeeService(Employee[] employees)
        {
            this.employees = employees;
        }

        public double AverageOfEmployeeAges()
        {
            throw new NotImplementedException();
        }

        public Employee[] FilterByAddress(string address)
        {
            throw new NotImplementedException();
        }

        public Employee[] GetAll()
        {
            throw new NotImplementedException();
        }

        public Employee[] SearchByFullName(string name)
        {
            return Array.FindAll(employees, e => e.FullName.ToLower() == name.ToLower());
        }

        public Employee[] SortByAge()
        {
            throw new NotImplementedException();
        }

        public int SumOfEmployeesAges()
        {
            throw new NotImplementedException();
        }
    }
}
