using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public class CelsiusToFahrenheitConverter : Converter
    {
        public string fromScale { get; } = "Цельсий";
        public string toScale { get; } = "Фаренгейт";

        public double Convert(double celsius)
        {
            return 1.8 * celsius + 32;
        }
    }
}
