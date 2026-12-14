// Лабораторна робота №7, тема 28: Музей
using System;
using System.Text;

namespace lab_07_museum
{
    internal class Program
    {
        // Довідкові масиви для таблиці відвідуваності (рядки — розділи, стовпці — дні)
        static readonly string[] Sections =
        {
            "Живопис", "Скульптура", "Графіка", "Археологія",
            "Нумізматика", "Зброя", "Текстиль", "Кераміка"
        };

        static readonly string[] Days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Нд" };

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool running = true;

            // Головний цикл меню: вийти можна лише через running = false
            while (running)
            {
                Console.WriteLine("=== Музей ===");
                Console.WriteLine("1 — про програму");
                Console.WriteLine("2 — таблиця вартості виставки експоната");
                Console.WriteLine("3 — відвідуваність розділів за тиждень");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");

                // Читаємо рядок, а не int: Enter чи літера не обвалять програму
                string? choice = Console.ReadLine();
                if (choice != null) choice = choice.Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;
                    case "2":
                        ShowCostTable();
                        Pause();
                        break;
                    case "3":
                        ShowAttendanceTable();
                        Pause();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("До побачення.");
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        // Пауза перед поверненням у меню
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }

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
            // Підсумкову величину звірте зі своїм рядком у документі «Наскрізний проєкт з ОПАМ»
            Console.WriteLine("Підсумкова величина: сумарна оцінна вартість експонатів.");
        }

        // Табулювання: вартість страхування й охорони залежно від тривалості виставки
        static void ShowCostTable()
        {
            double from = 0.5;      // початок проміжку, місяців
            double to = 6.0;        // кінець проміжку
            double step = 0.5;      // дробовий крок
            double itemValue = 250000;   // умовна оцінна вартість експоната, грн

            Console.WriteLine("Вартість виставки експоната (оцінка 250000 грн)");
            Console.WriteLine();
            Console.WriteLine($"{"Місяців",10}{"Страхування, грн",20}{"Охорона, грн",18}");
            Console.WriteLine(new string('-', 48));

            // 1e-9 — запас, щоб остання стрічка не зникла через неточність double
            for (double x = from; x <= to + 1e-9; x += step)
            {
                double insurance = itemValue * 0.004 * x;      // 0,4 % вартості за місяць
                double guard = 150 + 400 * Math.Sqrt(x);       // фіксована частина + зростання з часом
                Console.WriteLine($"{x,10:F1}{insurance,20:F2}{guard,18:F2}");
            }
        }

        // Таблиця з двома входами: розділи × дні тижня, з підсумками
        static void ShowAttendanceTable()
        {
            int rows = ReadSize("Кількість розділів (рядків)", Sections.Length);
            if (rows == 0) return;

            int cols = ReadSize("Кількість днів (стовпців)", Days.Length);
            if (cols == 0) return;

            Console.WriteLine();
            Console.WriteLine("Відвідувачі розділів за тиждень (умовні дані)");
            Console.WriteLine();

            // Шапка друкується до зовнішнього циклу
            Console.Write($"{"",-14}");
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{Days[c],8}");
            }
            Console.WriteLine($"{"Разом",8}");
            Console.WriteLine(new string('-', 14 + 8 * (cols + 1)));

            int[] colSums = new int[cols];  // підсумки по стовпцях
            int grandTotal = 0;             // загальний підсумок

            for (int r = 0; r < rows; r++)
            {
                int rowSum = 0;             // лічильник рядка — свіжий на кожному рядку
                Console.Write($"{Sections[r],-14}");

                for (int c = 0; c < cols; c++)
                {
                    int visitors = Visitors(r, c);
                    Console.Write($"{visitors,8}");   // Write, а не WriteLine
                    rowSum += visitors;
                    colSums[c] += visitors;
                }

                Console.WriteLine($"{rowSum,8}");     // перехід на новий рядок — після внутрішнього циклу
                grandTotal += rowSum;
            }

            // Рядок підсумків, вирівняний зі стовпцями
            Console.WriteLine(new string('-', 14 + 8 * (cols + 1)));
            Console.Write($"{"Разом",-14}");
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{colSums[c],8}");
            }
            Console.WriteLine($"{grandTotal,8}");
        }

        // Умовна кількість відвідувачів: у вихідні (Сб, Нд) більше
        static int Visitors(int row, int col)
        {
            int value = 20 + (row * 37 + col * 53) % 60;
            if (col >= 5) value += 40;
            return value;
        }

        // Читає розмір таблиці від 1 до max. Повертає 0 при помилці (і пише повідомлення)
        static int ReadSize(string prompt, int max)
        {
            Console.Write($"{prompt} (1–{max}): ");
            string? text = Console.ReadLine();
            if (!int.TryParse(text, out int n))
            {
                Console.WriteLine("Помилка: потрібно ввести ціле число.");
                return 0;
            }
            if (n <= 0)
            {
                Console.WriteLine("Помилка: число має бути більшим за нуль.");
                return 0;
            }
            if (n > max)
            {
                Console.WriteLine($"Помилка: максимум — {max}.");
                return 0;
            }
            return n;
        }
    }
}