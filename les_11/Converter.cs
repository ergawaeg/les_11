using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public interface Converter
    {
        string fromScale { get; }
        string toScale { get; }
        double Convert(double value);
    }
}
