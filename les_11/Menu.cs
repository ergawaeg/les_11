using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace ConsoleApp3
{
    public class Menu
    {
        public static bool Start()
        {
            string choise;
            Console.Write("\nВыберите пункт\n" +
                "1) 1\n" +
                "2) 4\n" +
                "3) 5\n" +
                "4) Выйти" +
                "\nВвод: ");
            choise = Console.ReadLine();
            switch (choise)
            {
                case "1":
                    Console.WriteLine("1) Из Цельсия в Фаренгейты");
                    Console.WriteLine("2) Из Цельсия в Кельвины");
                    Console.Write("Выбор: ");
                    string subChoice = Console.ReadLine();
                    Converter converter;

                    if (subChoice == "1")
                    {
                        converter = new CelsiusToFahrenheitConverter();
                        Console.Write($"Введите температуру в шкале '{converter.fromScale}': ");
                        double inputTemperature = Convert.ToDouble(Console.ReadLine());
                        double result = converter.Convert(inputTemperature);
                        Console.WriteLine($"Результат: {inputTemperature}  °{converter.fromScale} = {result} °{converter.toScale}");
                    }
                    else if (subChoice == "2")
                    {
                        converter = new CelsiusToKelvinConverter();
                        Console.Write($"Введите температуру в шкале '{converter.fromScale}': ");
                        double inputTemperature = Convert.ToDouble(Console.ReadLine());
                        double result = converter.Convert(inputTemperature);
                        Console.WriteLine($"Результат: {inputTemperature} °{converter.fromScale} = {result} °{converter.toScale}");
                    }
                    break;
                case "2":

                    Console.WriteLine("1) Менеджер");
                    Console.WriteLine("2) Глава отдела");
                    Console.Write("Выбор: ");
                    string positionChoice = Console.ReadLine();

                    Salary employee = null;

                    if (positionChoice == "1")
                    {
                        employee = new Manager();
                    }
                    else if (positionChoice == "2")
                    {
                        employee = new DepartmentHead();
                    }
                    else
                    {
                        Console.WriteLine("Неверный выбор должности.");
                        break;
                    }

                    Console.Write("Введите ФИО сотрудника: ");
                    employee.fullName = Console.ReadLine();

                    Console.Write("Введите количество рабочих дней: ");
                    if (int.TryParse(Console.ReadLine(), out int daysInput) && daysInput >= 0)
                    {
                        employee.workingDays = daysInput;
                        double baseSalary = employee.CalculateSalary();

                        Accounting accounting = new Accounting();
                        double tax = accounting.CalculateIncomeTax(employee, daysInput);

                        Console.WriteLine($"\nСотрудник: {employee.fullName}");
                        Console.WriteLine($"Отработано дней: {employee.workingDays}");
                        Console.WriteLine($"Начисленная зарплата: {baseSalary} руб.");
                        Console.WriteLine($"Подоходный налог (13%): {tax} руб.");
                        Console.WriteLine($"На руки: {baseSalary - tax} руб.");
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: Введено неверное количество дней!");
                    }
                    break;
                case "3":
                    Console.WriteLine("1) Стандартный клиент");
                    Console.WriteLine("2) VIP клиент");
                    Console.Write("Выбор: ");
                    string clientChoice = Console.ReadLine();

                    AntiCafeClient client;

                    if (clientChoice == "1")
                    {
                        client = new StandardClient();
                        Console.Write("Введите ФИО посетителя: ");
                        client.fullName = Console.ReadLine();
                        Console.Write("Введите количество часов пребывания: ");
                        int hoursInput = Convert.ToInt32(Console.ReadLine());
                        client.hours = hoursInput;
                        if (client is PrintConsole printer)
                        {
                            printer.Print();
                        }
                    }
                    else if (clientChoice == "2")
                    {
                        client = new VipClient();
                        Console.Write("Введите ФИО посетителя: ");
                        client.fullName = Console.ReadLine();
                        Console.Write("Введите количество часов пребывания: ");
                        int hoursInput = Convert.ToInt32(Console.ReadLine());
                        client.hours = hoursInput;
                        if (client is PrintConsole printer)
                        {
                            printer.Print();
                        }

                    }
                    break;
                default:
                    Console.Write("\nВыход... ");
                    return false;
            }
            return true;
        }
    }
}

