using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal interface IEmployeService
    {
        Employee[] GetAll();
        Employee[] SearchByFullName(string name);
        Employee[] FilterByAddress(string address);
        Employee[] SortByAge();
        int SumOfEmployeesAges();
        double AverageOfEmployeeAges();
    }
}
