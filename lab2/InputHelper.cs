using System;

namespace Lab2
{
    // Безопасный ввод: тип + диапазон. Все методы экземплярные.
    public class InputHelper
    {
        public string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(s))
                {
                    return s.Trim();
                }
                Console.WriteLine("  ! Ошибка: строка не должна быть пустой.");
            }
        }

        public string ReadOptionalString(string prompt)
        {
            Console.Write(prompt);
            string s = Console.ReadLine();
            return s == null ? string.Empty : s.Trim();
        }

        public int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                int value;
                if (int.TryParse(s, out value))
                {
                    return value;
                }
                Console.WriteLine("  ! Ошибка: \"" + s + "\" — не целое число.");
            }
        }

        public int ReadIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                int value = ReadInt(prompt);
                if (value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine("  ! Ошибка: число " + value + " вне диапазона [" + min + "; " + max + "].");
            }
        }
    }
}