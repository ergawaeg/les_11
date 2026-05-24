using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public class Manager : Salary
    {
        public string fullName { get; set; }
        public int workingDays { get; set; }

        public double CalculateSalary()
        {
            return workingDays * 1000.0;
        }
    }
}
