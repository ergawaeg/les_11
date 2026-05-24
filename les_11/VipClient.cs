using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public class VipClient : AntiCafeClient, PrintConsole
    {

        public static double HourlyRate = 150.0;
        public string fullName { get; set; }
        public int hours { get; set; }

        public double TotalCost()
        {
            double baseCost = hours * HourlyRate;
            return baseCost + (baseCost * 0.05);
        }

        public void Print()
        {
            Console.WriteLine($"\n[VIP клиент]");
            Console.WriteLine($"ФИО посетителя: {fullName}");
            Console.WriteLine($"Количество часов: {hours}");
            Console.WriteLine($"Стоимость часа: {HourlyRate} руб.");
            Console.WriteLine($"Полная стоимость (с учетом 5% налога): {TotalCost()} руб.");
        }
    }
}
