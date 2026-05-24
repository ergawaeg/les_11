using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public interface Salary
    {
        string fullName { get; set; }
        int workingDays { get; set; }
        double CalculateSalary();
    }
}
