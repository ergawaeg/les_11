using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public class StandardClient : AntiCafeClient, PrintConsole
    {
        public static double HourlyRate = 100.0;

        public string fullName { get; set; }
        public int hours { get; set; }

        public double TotalCost()
        {
            return hours * HourlyRate;
        }
        public void Print()
        {
            Console.WriteLine($"\n[Стандартный клиент]");
            Console.WriteLine($"ФИО посетителя: {fullName}");
            Console.WriteLine($"Количество часов: {hours}");
            Console.WriteLine($"Стоимость часа: {HourlyRate} руб.");
            Console.WriteLine($"Полная стоимость: {TotalCost()} руб.");
        }
    }
}
