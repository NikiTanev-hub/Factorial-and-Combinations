using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
	internal class CustomMath
	{
		private static double tau;
		public static double Tau
		{
			get { return tau; }
		}
		static CustomMath()
		{
			tau = 2*Math.PI;
		}
		public static double Circumference(double r)
		{
			double result = 0;
			result = tau*r;
			return result;
		}
		public static double Factorial(double n)
		{
			int result = 1;
			for (int i = 1; i <= n; i++)
			{
				result = result * i;
				 
			}
			return result;
		}
		public static double Combinations(double n,double k)
		{

			
			double nFact = 1;
			for (int i = 1; i <=n; i++)
			{
				nFact = nFact * i;
			}

			double kFact = 1;
			for (int i = 1; i <= k ; i++)
			{
				kFact = kFact * i;
			}

			double resultOtRazlika = 1;
			double razlika ;
			razlika = n - k;

			for (int i = 1; i <= razlika; i++)
			{
				resultOtRazlika = resultOtRazlika * i;
			}

			double result = 0;
			result = nFact/(kFact*resultOtRazlika);
			return result;
			
			//double razlika = n - k;
			//return CustomMath.Factorial(n)/(CustomMath.Factorial(k)*CustomMath.Factorial(razlika));
		}

	}
}
