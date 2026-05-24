using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public interface AntiCafeClient
    {
        static double hourlyRate;

        string fullName { get; set; }
        int hours { get; set; }
        double TotalCost();

    }
}
