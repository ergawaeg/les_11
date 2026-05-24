using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public class Accounting
    {
        public double CalculateIncomeTax(Salary employee, int days)
        {
            employee.workingDays = days;
            double salary = employee.CalculateSalary();
            return salary * 0.13;
        }
    }
}
