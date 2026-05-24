using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public class CelsiusToKelvinConverter : Converter
    {
        public string fromScale { get; } = "Цельсий";
        public string toScale { get; } = "Кельвин";

        public double Convert(double celsius)
        {
            return 273.15 + celsius;
        }
    }
}
