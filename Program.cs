// Лабораторна робота №9, тема 10: Музей
using System;
using System.Text;

namespace lab_07_museum
{
    internal class Program
    {
        // Main: тільки змінні, цикл меню і switch з однорядковими викликами
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool running = true;
            const int Capacity = 100;
            double[] values = new double[Capacity];
            int count = 0;

            const double ItemValue = 250000;
            string[] Sections =
            {
                "Живопис", "Скульптура", "Графіка", "Археологія",
                "Нумізматика", "Зброя", "Текстиль", "Кераміка"
            };
            string[] Days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Нд" };

            while (running)
            {
                ShowMenu();
                string choice = ReadMenuChoice();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": ShowCostTable(ItemValue); Pause(); break;
                    case "3": ShowAttendanceTable(Sections, Days); Pause(); break;
                    case "4":
                        double newPrice = ReadDouble("Оцінна вартість експоната, грн", 1, 100000000);
                        AddValue(values, ref count, newPrice, Capacity);
                        Pause();
                        break;
                    case "5":
                        PrintValuesTable(values, count);
                        Pause();
                        break;
                    case "6":
                        ShowValuesStatistics(values, count);
                        Pause();
                        break;
                    case "7":
                        RunReferenceExperiment();
                        Pause();
                        break;
                    case "8":
                        if (count == 0)
                        {
                            Console.WriteLine("Список порожній, видаляти нічого.");
                        }
                        else
                        {
                            int num = ReadInt("Введіть номер запису для видалення", 1, count);
                            RemoveAt(values, ref count, num - 1);
                        }
                        Pause();
                        break;
                    case "0": running = false; break;
                    default: ShowUnknownChoice(); Pause(); break;
                }
            }

            Console.WriteLine("До побачення.");
        }

        // ---------- Меню та службові методи ----------

        static void ShowMenu()
        {
            Console.WriteLine("=== Музей ===");
            Console.WriteLine("1 — про програму");
            Console.WriteLine("2 — таблиця вартості виставки експоната");
            Console.WriteLine("3 — відвідуваність розділів за тиждень");
            Console.WriteLine("4 — додати оцінну вартість експоната");
            Console.WriteLine("5 — показати таблицю оцінних вартостей");
            Console.WriteLine("6 — статистика вартостей (пошук максимуму через out)");
            Console.WriteLine("7 — дослід: значення проти посилання");
            Console.WriteLine("8 — видалити запис за номером");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        static string ReadMenuChoice()
        {
            string? choice = Console.ReadLine();
            Console.WriteLine();
            if (choice == null) return "";
            return choice.Trim();
        }

        static void ShowUnknownChoice()
        {
            Console.WriteLine("Невідомий пункт меню. Введіть цифру від 0 до 8.");
        }

        static void Pause()
        {
            Console.WriteLine();
            Console.Write("Натисніть Enter, щоб продовжити...");
            Console.ReadLine();
            Console.WriteLine();
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write($"{prompt} ({min}..{max}): ");
                string? raw = Console.ReadLine();
                if (int.TryParse(raw, out int value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Помилка: введіть ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write($"{prompt} ({min}..{max}): ");
                string? raw = Console.ReadLine();
                if (double.TryParse(raw, out double value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Помилка: введіть число від {min} до {max}.");
            }
        }

        // ---------- Пункт 1: інформація про програму ----------

        static void ShowAbout()
        {
            Console.WriteLine("Інформаційна система «Музей» (Лабораторна робота №9).");
            Console.WriteLine("Функції: розрахунок вартості виставки, облік відвідуваності,");
            Console.WriteLine("робота з масивом оцінних вартостей експонатів (ref, out, зсув).");
        }

        // ---------- Пункт 2: таблиця вартості виставки ----------

        static void ShowCostTable(double ItemValue)
        {
            double start = ReadDouble("Початкова тривалість (місяців)", 0.5, 60);
            double end = ReadDouble("Кінцева тривалість (місяців)", start, 60);
            double step = ReadDouble("Крок (місяців)", 0.1, 12);
            Console.WriteLine();
            PrintCostTable(start, end, step, ItemValue);
        }

        static void PrintCostTable(double start, double end, double step, double ItemValue)
        {
            Console.WriteLine($"Вартість виставки експоната (оцінка {ItemValue:F0} грн)");
            Console.WriteLine();
            Console.WriteLine($"{"Місяців",10}{"Страхування, грн",20}{"Охорона, грн",18}");
            Console.WriteLine(new string('-', 48));

            for (double x = start; x <= end + 1e-9; x += step)
            {
                double insurance = CalculateInsurance(ItemValue, x);
                double guard = CalculateGuardCost(x);
                Console.WriteLine($"{x,10:F1}{insurance,20:F2}{guard,18:F2}");
            }
        }

        static double CalculateInsurance(double itemValue, double months)
        {
            return itemValue * 0.004 * months;
        }

        static double CalculateGuardCost(double months)
        {
            return 1500.0 * months;
        }

        // ---------- Пункт 3: таблиця відвідуваності ----------

        static void ShowAttendanceTable(string[] Sections, string[] Days)
        {
            int rows = ReadInt("Кількість розділів (рядків)", 1, Sections.Length);
            int cols = ReadInt("Кількість днів (стовпців)", 1, Days.Length);
            Console.WriteLine();
            Console.WriteLine("Відвідувачі розділів за тиждень (умовні дані)");
            Console.WriteLine();
            PrintAttendanceTable(rows, cols, Sections, Days);
        }

        static int TableWidth(int cols)
        {
            return 14 + cols * 8 + 8;
        }

        static void PrintAttendanceHeader(int cols, string[] Days)
        {
            Console.Write($"{"Розділ",-14}");
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{Days[c],8}");
            }
            Console.WriteLine($"{"Разом",8}");
            Console.WriteLine(new string('-', TableWidth(cols)));
        }

        static int CalculateVisitors(int r, int c)
        {
            return 45 + r * 12 + c * 9;
        }

        static void PrintAttendanceTable(int rows, int cols, string[] Sections, string[] Days)
        {
            PrintAttendanceHeader(cols, Days);

            int[] colSums = new int[cols];
            int grandTotal = 0;

            for (int r = 0; r < rows; r++)
            {
                int rowSum = 0;
                Console.Write($"{Sections[r],-14}");

                for (int c = 0; c < cols; c++)
                {
                    int visitors = CalculateVisitors(r, c);
                    Console.Write($"{visitors,8}");
                    rowSum += visitors;
                    colSums[c] += visitors;
                }

                Console.WriteLine($"{rowSum,8}");
                grandTotal += rowSum;
            }

            Console.WriteLine(new string('-', TableWidth(cols)));
            Console.Write($"{"Разом",-14}");
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{colSums[c],8}");
            }
            Console.WriteLine($"{grandTotal,8}");
        }

        // ---------- Пункти 4–8: робота з масивом вартостей (ref, out, зсув) ----------

        static void AddValue(double[] values, ref int count, double newValue, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Помилка: масив заповнений (максимум 100 записів).");
                return;
            }
            values[count] = newValue;
            count++;
            Console.WriteLine($"Додано експонат вартістю {newValue:F2} грн. Усього записів: {count}.");
        }

        static void PrintValuesTable(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Список оцінних вартостей порожній.");
                return;
            }
            Console.WriteLine($"{"№",4}{"Оцінна вартість, грн",24}");
            Console.WriteLine(new string('-', 28));
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,4}{values[i],24:F2}");
            }
        }

        static bool FindMax(double[] values, int count, out double maxVal, out int maxIndex)
        {
            if (count <= 0)
            {
                maxVal = 0;
                maxIndex = -1;
                return false;
            }
            maxVal = values[0];
            maxIndex = 0;
            for (int i = 1; i < count; i++)
            {
                if (values[i] > maxVal)
                {
                    maxVal = values[i];
                    maxIndex = i;
                }
            }
            return true;
        }

        static void ShowValuesStatistics(double[] values, int count)
        {
            if (!FindMax(values, count, out double maxVal, out int maxIndex))
            {
                Console.WriteLine("Масив порожній: немає даних для статистики.");
                return;
            }
            double sum = 0;
            for (int i = 0; i < count; i++) sum += values[i];
            double avg = sum / count;

            Console.WriteLine($"Кількість експонатів: {count}");
            Console.WriteLine($"Сумарна вартість: {sum:F2} грн");
            Console.WriteLine($"Середня вартість: {avg:F2} грн");
            Console.WriteLine($"Найдорожчий експонат: №{maxIndex + 1} ({maxVal:F2} грн)");
        }

        static void TryChangeInt(int number)
        {
            number += 500;
        }

        static void ChangeFirstElement(double[] arr)
        {
            if (arr.Length > 0) arr[0] += 500;
        }

        static void RunReferenceExperiment()
        {
            int price = 1000;
            double[] sampleArray = { 1000, 2000, 3000 };

            Console.WriteLine($"До виклику: int price = {price}, sampleArray[0] = {sampleArray[0]}");
            TryChangeInt(price);
            ChangeFirstElement(sampleArray);
            Console.WriteLine($"Після виклику: int price = {price} (копія не змінила оригінал), sampleArray[0] = {sampleArray[0]} (масив змінився)");
        }

        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (count <= 0 || index < 0 || index >= count)
            {
                Console.WriteLine("Помилка: некоректний номер запису або список порожній.");
                return;
            }
            double removed = values[index];
            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }
            values[count - 1] = 0;
            count--;
            Console.WriteLine($"Видалено запис №{index + 1} ({removed:F2} грн). Залишилось: {count}.");
        }
    }
}
    
    