using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public class DepartmentHead : Salary
    {
        public string fullName { get; set; }
        public int workingDays { get; set; }

        public double CalculateSalary()
        {
            return workingDays * 2500.0;
        }
    }
}
