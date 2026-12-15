// Лабораторна робота №8, тема 28: Музей
using System;
using System.Globalization;
using System.Text;

namespace lab_07_museum
{
    internal class Program
    {
        // Умовна оцінна вартість експоната для розрахунків, грн
        const double ItemValue = 250000;

        // Довідкові масиви для таблиці відвідуваності (рядки — розділи, стовпці — дні)
        static readonly string[] Sections =
        {
            "Живопис", "Скульптура", "Графіка", "Археологія",
            "Нумізматика", "Зброя", "Текстиль", "Кераміка"
        };

        static readonly string[] Days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Нд" };

        // Main: тільки змінні, цикл меню і switch з однорядковими викликами
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = ReadMenuChoice();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": ShowCostTable(); Pause(); break;
                    case "3": ShowAttendanceTable(); Pause(); break;
                    case "0": running = false; break;
                    default: ShowUnknownChoice(); Pause(); break;
                }
            }

            Console.WriteLine("До побачення.");
        }

        // ---------- Меню та службові методи ----------

        // Виводить головне меню
        static void ShowMenu()
        {
            Console.WriteLine("=== Музей ===");
            Console.WriteLine("1 — про програму");
            Console.WriteLine("2 — таблиця вартості виставки експоната");
            Console.WriteLine("3 — відвідуваність розділів за тиждень");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        // Читає пункт меню як рядок: Enter чи літера не обвалять програму
        static string ReadMenuChoice()
        {
            string? choice = Console.ReadLine();
            Console.WriteLine();
            if (choice == null) return "";
            return choice.Trim();
        }

        // Повідомлення про неправильний пункт меню
        static void ShowUnknownChoice()
        {
            Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
        }

        // Пауза перед поверненням у меню
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }

        // ---------- Читання чисел з перевіркою ----------

        // Питає дробове число, поки не отримає значення в межах [min; max]
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write($"{prompt} ({min}–{max}): ");
                string text = Console.ReadLine() ?? "";

                // Приймаємо і крапку, і кому як роздільник
                string normalized = text.Trim().Replace(',', '.');

                if (!double.TryParse(normalized, NumberStyles.Float,
                        CultureInfo.InvariantCulture, out double value))
                {
                    Console.WriteLine("Помилка: потрібно ввести число.");
                    continue;
                }

                // Запис через ! відсікає й NaN
                if (!(value >= min && value <= max))
                {
                    Console.WriteLine($"Помилка: значення має бути від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        // Те саме для цілих чисел
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write($"{prompt} ({min}–{max}): ");
                string text = Console.ReadLine() ?? "";

                if (!int.TryParse(text.Trim(), NumberStyles.Integer,
                        CultureInfo.InvariantCulture, out int value))
                {
                    Console.WriteLine("Помилка: потрібно ввести ціле число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        // ---------- Пункт 1: довідка ----------

        // Довідка: тема, сутності, поля головної сутності з типами
        static void ShowAbout()
        {
            Console.WriteLine("Тема: Музей. Облік експонатів і розділів експозиції.");
            Console.WriteLine("Сутності: Користувач, Експонат, Розділ експозиції (довідник).");
            Console.WriteLine("Головна сутність: Експонат. Полів: 8.");
            Console.WriteLine();
            Console.WriteLine($"{"Поле",-28}{"Тип",-8}");
            Console.WriteLine(new string('-', 36));
            Console.WriteLine($"{"Інвентарний номер",-28}{"int",-8}");
            Console.WriteLine($"{"Назва",-28}{"string",-8}");
            Console.WriteLine($"{"Автор",-28}{"string",-8}");
            Console.WriteLine($"{"Рік створення",-28}{"int",-8}");
            Console.WriteLine($"{"Код розділу експозиції",-28}{"int",-8}");
            Console.WriteLine($"{"Оцінна вартість",-28}{"double",-8}");
            Console.WriteLine($"{"Стан",-28}{"string",-8}");
            Console.WriteLine($"{"Чи виставлений",-28}{"bool",-8}");
            Console.WriteLine();
            Console.WriteLine("Підсумкова величина: сумарна оцінна вартість експонатів.");
        }

        // ---------- Пункт 2: табулювання ----------

        // Вартість страхування за місяць виставки: 0,4 % оцінної вартості. Тільки рахує й повертає
        static double CalculateInsurance(double itemValue, double months)
        {
            return itemValue * 0.004 * months;
        }

        // Вартість охорони: фіксована частина плюс складова, що росте з часом
        static double CalculateGuardCost(double months)
        {
            return 150 + 400 * Math.Sqrt(months);
        }

        // Питає межі й крок та будує таблицю
        static void ShowCostTable()
        {
            Console.WriteLine("Табулювання вартості виставки експоната");
            Console.WriteLine();

            double start = ReadDouble("Початок, місяців", 0.1, 60);
            double end = ReadDouble("Кінець, місяців", start, 60);
            double step = ReadDouble("Крок, місяців", 0.1, 60);

            Console.WriteLine();
            PrintCostTable(start, end, step);
        }

        // Друкує таблицю: початок, кінець і крок приходять параметрами
        static void PrintCostTable(double start, double end, double step)
        {
            Console.WriteLine($"Вартість виставки експоната (оцінка {ItemValue:F0} грн)");
            Console.WriteLine();
            Console.WriteLine($"{"Місяців",10}{"Страхування, грн",20}{"Охорона, грн",18}");
            Console.WriteLine(new string('-', 48));

            // 1e-9 — запас, щоб остання стрічка не зникла через неточність double
            for (double x = start; x <= end + 1e-9; x += step)
            {
                double insurance = CalculateInsurance(ItemValue, x);
                double guard = CalculateGuardCost(x);
                Console.WriteLine($"{x,10:F2}{insurance,20:F2}{guard,18:F2}");
            }
        }

        // ---------- Пункт 3: таблиця з двома входами ----------

        // Питає розміри та будує таблицю
        static void ShowAttendanceTable()
        {
            int rows = ReadInt("Кількість розділів", 1, Sections.Length);
            int cols = ReadInt("Кількість днів", 1, Days.Length);

            Console.WriteLine();
            Console.WriteLine("Відвідувачі розділів за тиждень (умовні дані)");
            Console.WriteLine();
            PrintAttendanceTable(rows, cols);
        }

        // Повна ширина таблиці в символах
        static int TableWidth(int cols)
        {
            return 14 + 8 * (cols + 1);
        }

        // Умовна кількість відвідувачів: у вихідні (Сб, Нд) більше
        static int CalculateVisitors(int row, int col)
        {
            int value = 20 + (row * 37 + col * 53) % 60;
            if (col >= 5) value += 40;
            return value;
        }

        // Шапка таблиці: назви днів і роздільна лінія
        static void PrintAttendanceHeader(int cols)
        {
            Console.Write($"{"",-14}");
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{Days[c],8}");
            }
            Console.WriteLine($"{"Разом",8}");
            Console.WriteLine(new string('-', TableWidth(cols)));
        }

        // Таблиця розділи × дні з підсумками по рядках і стовпцях
        static void PrintAttendanceTable(int rows, int cols)
        {
            PrintAttendanceHeader(cols);

            int[] colSums = new int[cols];  // підсумки по стовпцях
            int grandTotal = 0;             // загальний підсумок

            for (int r = 0; r < rows; r++)
            {
                int rowSum = 0;             // лічильник рядка — свіжий на кожному рядку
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
    }
}