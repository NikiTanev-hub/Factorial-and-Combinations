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
			Console.WriteLine("Please enter radius: ");
			double r = double.Parse(Console.ReadLine());
			Console.WriteLine($"Circumference: {CustomMath.Circumference(r)}");

			Console.WriteLine("Please enter a whole number: ");
			int nInt = int.Parse(Console.ReadLine());
			Console.WriteLine($"Factorial: {CustomMath.Factorial(nInt)}");

			Console.WriteLine("Please enter n & k: ");
			var str = Console.ReadLine().Split().Select(double.Parse).ToArray();
			//double nDouble = double.Parse(Console.ReadLine());
			//double kDouble = double.Parse(Console.ReadLine());
			//Console.WriteLine($"Combinations: {CustomMath.Combinations( nDouble, kDouble)}");
			Console.WriteLine($"Combinations: {CustomMath.Combinations(str[0], str[1])}");

		}
	}
}
