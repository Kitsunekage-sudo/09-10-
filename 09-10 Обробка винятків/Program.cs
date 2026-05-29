using System;
using System.Collections.Generic;
using System.Globalization;

namespace Homework
{
    class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.WriteLine("=== Меню ===");
                Console.WriteLine("1) Конвертація між системами числення (int)");
                Console.WriteLine("2) Слово -> цифра (0..9)");
                Console.WriteLine("3) Тест 'Закордонний паспорт'");
                Console.WriteLine("4) Обчислення логічного виразу");
                Console.WriteLine("0) Вихід");
                Console.Write("Виберіть пункт: ");

                string? cmd = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (cmd)
                    {
                        case "1": RunNumberConverter(); break;
                        case "2": RunWordToDigit(); break;
                        case "3": RunPassportDemo(); break;
                        case "4": RunLogicEvaluator(); break;
                        case "0": return;
                        default: Console.WriteLine("Невідомий пункт меню.\n"); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}\n");
                }
            }
        }

        // -------------------- Task 1 --------------------
        static void RunNumberConverter()
        {
            Console.WriteLine("Доступні основи: 2, 8, 10, 16");
            int fromBase = ReadBase("Введіть основу вихідної системи: ");
            int toBase = ReadBase("Введіть основу цільової системи: ");

            Console.Write($"Введіть число у базі {fromBase}: ");
            string? src = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(src))
                throw new ArgumentException("Порожній ввід.");

            
            int value = ParseIntInBase(src, fromBase); 

            string result = ConvertToBase(value, toBase);
            Console.WriteLine($"Результат: {result}\n");
        }

        static int ReadBase(string prompt)
        {
            Console.Write(prompt);
            if (!int.TryParse(Console.ReadLine(), out int b) || (b != 2 && b != 8 && b != 10 && b != 16))
                throw new ArgumentException("Основа повинна бути однією з: 2, 8, 10, 16.");
            return b;
        }

        static int ParseIntInBase(string text, int numberBase)
        {
            
            bool negative = false;
            int i = 0;
            if (text[0] == '+' || text[0] == '-')
            {
                negative = text[0] == '-';
                i = 1;
                if (text.Length == 1) throw new FormatException("Немає цифр після знака.");
            }

            long acc = 0;
            for (; i < text.Length; i++)
            {
                int d = DigitValue(text[i]);
                if (d < 0 || d >= numberBase)
                    throw new FormatException($"Недопустимий символ '{text[i]}' для бази {numberBase}.");

                acc = acc * numberBase + d;

              
                long limPos = int.MaxValue;
                long limNeg = (long)int.MaxValue + 1;

                if (!negative && acc > limPos)
                    throw new OverflowException("Число виходить за межі типу int.");
                if (negative && acc > limNeg)
                    throw new OverflowException("Число виходить за межі типу int.");
            }

            int res = (int)(negative ? -acc : acc);
            return res;

            static int DigitValue(char ch)
            {
                if (ch >= '0' && ch <= '9') return ch - '0';
                if (ch >= 'A' && ch <= 'F') return 10 + (ch - 'A');
                if (ch >= 'a' && ch <= 'f') return 10 + (ch - 'a');
                return -1;
            }
        }

        static string ConvertToBase(int value, int numberBase)
        {
            if (numberBase == 10) return value.ToString(CultureInfo.InvariantCulture);

            if (value == 0) return "0";
            bool negative = value < 0;
            uint u = (uint)(negative ? -value : value);

            const string digits = "0123456789ABCDEF";
            Span<char> buf = stackalloc char[35]; 
            int pos = buf.Length;

            while (u > 0)
            {
                uint rem = u % (uint)numberBase;
                u /= (uint)numberBase;
                buf[--pos] = digits[(int)rem];
            }
            if (negative) buf[--pos] = '-';
            return new string(buf[pos..]);
        }

        
        static void RunWordToDigit()
        {
            Console.Write("Введіть слово (0..9), наприклад: zero/one/two/...: ");
            string? w = Console.ReadLine()?.Trim().ToLowerInvariant();

            var map = new Dictionary<string, int>
            {
                ["zero"] = 0,
                ["one"] = 1,
                ["two"] = 2,
                ["three"] = 3,
                ["four"] = 4,
                ["five"] = 5,
                ["six"] = 6,
                ["seven"] = 7,
                ["eight"] = 8,
                ["nine"] = 9,

                
                ["нуль"] = 0,
                ["ноль"] = 0,
                ["один"] = 1,
                ["два"] = 2,
                ["три"] = 3,
                ["чотири"] = 4,
                ["четыре"] = 4,
                ["п'ять"] = 5,
                ["пять"] = 5,
                ["шість"] = 6,
                ["шесть"] = 6,
                ["сім"] = 7,
                ["семь"] = 7,
                ["вісім"] = 8,
                ["восемь"] = 8,
                ["дев'ять"] = 9,
                ["девять"] = 9
            };

            if (string.IsNullOrWhiteSpace(w) || !map.TryGetValue(w, out int d))
                throw new ArgumentException("Невірне слово для цифри 0..9.");

            Console.WriteLine($"Цифра: {d}\n");
        }

        // -------------------- Task 3 --------------------
        class ForeignPassport
        {
            
            public string Number { get; }
            public string FullName { get; }
            public DateTime IssueDate { get; }
            public DateTime ExpiryDate { get; }
            public string Citizenship { get; }

            public ForeignPassport(string number, string fullName, DateTime issueDate, DateTime expiryDate, string citizenship)
            {
                
                if (string.IsNullOrWhiteSpace(number))
                    throw new ArgumentException("Номер паспорта порожній.");
                if (!IsValidNumber(number))
                    throw new ArgumentException("Невірний формат номера паспорта (очікується, напр.: AB123456).");

                if (string.IsNullOrWhiteSpace(fullName) || fullName.Trim().Length < 3)
                    throw new ArgumentException("ПІБ занадто коротке.");

                if (expiryDate <= issueDate)
                    throw new ArgumentException("Дата закінчення має бути після дати видачі.");

                if (issueDate > DateTime.UtcNow.AddDays(1))
                    throw new ArgumentException("Дата видачі у майбутньому.");

                if (string.IsNullOrWhiteSpace(citizenship))
                    throw new ArgumentException("Громадянство порожнє.");

                Number = number.ToUpperInvariant();
                FullName = fullName.Trim();
                IssueDate = issueDate;
                ExpiryDate = expiryDate;
                Citizenship = citizenship.Trim();
            }

            static bool IsValidNumber(string s)
            {
                s = s.Trim();
                if (s.Length < 8 || s.Length > 9) return false;
                
                if (!char.IsLetter(s[0]) || !char.IsLetter(s[1])) return false;
                for (int i = 2; i < s.Length; i++)
                    if (!char.IsDigit(s[i])) return false;
                return true;
            }

            public override string ToString()
            {
                return $"{Number} | {FullName} | {Citizenship} | issued {IssueDate:yyyy-MM-dd} -> expires {ExpiryDate:yyyy-MM-dd}";
            }
        }

        static void RunPassportDemo()
        {
            Console.Write("Номер (напр. AB123456): ");
            string number = Console.ReadLine() ?? "";

            Console.Write("ПІБ: ");
            string fullName = Console.ReadLine() ?? "";

            Console.Write("Дата видачі (yyyy-MM-dd): ");
            if (!DateTime.TryParseExact(Console.ReadLine(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime issue))
                throw new ArgumentException("Невірний формат дати видачі.");

            Console.Write("Дата закінчення (yyyy-MM-dd): ");
            if (!DateTime.TryParseExact(Console.ReadLine(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime expiry))
                throw new ArgumentException("Невірний формат дати закінчення.");

            Console.Write("Громадянство: ");
            string citiz = Console.ReadLine() ?? "";

            var pass = new ForeignPassport(number, fullName, issue, expiry, citiz);
            Console.WriteLine("ОК: " + pass + "\n");
        }

        // -------------------- Task 4 --------------------
        
        static void RunLogicEvaluator()
        {
            Console.Write("Введіть вираз (напр. 3>2, 7 <= 3, -10!=+10): ");
            string? expr = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(expr))
                throw new ArgumentException("Порожній вираз.");

            bool result = EvaluateComparison(expr);
            Console.WriteLine($"Результат: {result}\n");
        }

        static bool EvaluateComparison(string expr)
        {
            
            string s = expr.Replace(" ", "");

            
            string[] ops = new[] { "<=", ">=", "==", "!=", "<", ">" }; 
            string? op = null;
            int pos = -1;

            foreach (var o in ops)
            {
                pos = s.IndexOf(o, StringComparison.Ordinal);
                if (pos >= 0) { op = o; break; }
            }
            if (op == null)
                throw new FormatException("Не знайдено оператор порівняння (<,>,<=,>=,==,!=).");

            string left = s[..pos];
            string right = s[(pos + op.Length)..];

            if (left.Length == 0 || right.Length == 0)
                throw new FormatException("Вираз має вигляд: <int><op><int>.");

           
            if (!int.TryParse(left, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int a))
                throw new OverflowException("Ліва частина не є цілим числом int.");
            if (!int.TryParse(right, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int b))
                throw new OverflowException("Права частина не є цілим числом int.");

            return op switch
            {
                "<" => a < b,
                ">" => a > b,
                "<=" => a <= b,
                ">=" => a >= b,
                "==" => a == b,
                "!=" => a != b,
                _ => throw new InvalidOperationException("Невідомий оператор.")
            };
        }
    }
}
