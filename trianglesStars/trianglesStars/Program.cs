using System;
using System.Xml;

namespace triangleStars // Note: actual namespace depends on the project name.
{
    internal class Program
    {
        const string star = "* ";

        static void Main(string[] args)
        
        //   *
        //  ***
        // *****
        //*******

        {
            Console.Write("Input number for lines: ");

            int input = int.Parse(Console.ReadLine());

            Console.Write("Input number of triangles: ");

            int numOfTriangles = int.Parse(Console.ReadLine());

            Console.Clear();

            for (int triangle = 0; triangle < numOfTriangles; triangle++)
            {
                Console.WriteLine($"Triangle no: {triangle + 1}");

                for (int rowCount = 0; rowCount < input; rowCount++)
                {
                    //  string output = star * (i + 1);
                    //Console.WriteLine("*" * input);
                    for (int starCount = 0; starCount < rowCount + 1; starCount++)
                    {
                        Console.Write("* ");
                    }
                    Console.WriteLine();
                }
                Console.WriteLine();
            }
        }
    }
}

