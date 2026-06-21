using System;

namespace DecimalHomework
{
    public struct DecimalNumber
    {
        public int Value;

        public DecimalNumber(int value)
        {
            Value = value;
        }

        public string ToBinary()
        {
            return Convert.ToString(Value, 2);
        }

        public string ToOctal()
        {
            return Convert.ToString(Value, 8);
        }

        public string ToHexadecimal()
        {

            return Convert.ToString(Value, 16).ToUpper();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            DecimalNumber number = new DecimalNumber(156);

            Console.WriteLine($"--- Переведення числа {number.Value} ---");

            string binary = number.ToBinary();
            Console.WriteLine($"Двiйкова: {binary}");

            string octal = number.ToOctal();
            Console.WriteLine($"Вiсiмкова: {octal}");

            string hex = number.ToHexadecimal();
            Console.WriteLine($"Шiстнадцяткова: {hex}");

            Console.ReadLine();
        }
    }
}