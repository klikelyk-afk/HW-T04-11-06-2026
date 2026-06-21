using System;

namespace VectorHomework
{
    public struct Vector3D
    {
        public double X;
        public double Y;
        public double Z;


        public Vector3D(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public Vector3D Multiply(double number)
        {
            return new Vector3D(X * number, Y * number, Z * number);
        }

        public Vector3D Add(Vector3D other)
        {
            return new Vector3D(X + other.X, Y + other.Y, Z + other.Z);
        }

        public Vector3D Subtract(Vector3D other)
        {
            return new Vector3D(X - other.X, Y - other.Y, Z - other.Z);
        }

        public void Print(string vectorName)
        {
            Console.WriteLine($"{vectorName}: ({X}, {Y}, {Z})");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {

            Vector3D vector1 = new Vector3D(1.0, 2.0, 3.0);
            Vector3D vector2 = new Vector3D(4.0, 5.0, 6.0);

            Console.WriteLine("--- Початковi вектори ---");
            vector1.Print("Вектор 1");
            vector2.Print("Вектор 2");
            Console.WriteLine();

            Vector3D multiplied = vector1.Multiply(3);
            multiplied.Print("Вектор 1 * 3");

            Vector3D sum = vector1.Add(vector2);
            sum.Print("Вектор 1 + Вектор 2");

            Vector3D difference = vector1.Subtract(vector2);
            difference.Print("Вектор 1 - Вектор 2");

            Console.ReadLine();
        }
    }
}