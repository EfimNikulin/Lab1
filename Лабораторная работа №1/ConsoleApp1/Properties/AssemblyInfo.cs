using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            { 
                bool continueCalculations = true;
                List<string> history = new List<string>();

                Console.WriteLine("Калькулятор с историей операций");

                while (continueCalculations)
                {
                    try
                    {
                        // Ввод двух чисел
                        Console.Write("Введите первое число: ");
                        int num1 = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Введите второе число: ");
                        int num2 = Convert.ToInt32(Console.ReadLine());

                        // Основной цикл меню для текущих чисел
                        bool sameNumbers = true;
                        while (sameNumbers)
                        {
                            // Показать меню
                            Console.WriteLine("\nВыберите операцию:");
                            Console.WriteLine("1. Сложение");
                            Console.WriteLine("2. Вычитание");
                            Console.WriteLine("3. Умножение");
                            Console.WriteLine("4. Деление");
                            Console.WriteLine("5. Выход");
                            Console.WriteLine("6. Ввести новые числа");
                            Console.Write("Ва�