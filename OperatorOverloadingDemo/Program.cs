// Chris Cascioli
// 12/2/26
// Demo of operator overloading

namespace OperatorOverloadingDemo
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("Testing operators");
			Console.WriteLine(5 + 2);
			Console.WriteLine("a" + "b");
			Console.WriteLine();

			Console.WriteLine("Creating bags of money");
			BagOfMoney b1 = new BagOfMoney(10, 2, 1, 1);
			BagOfMoney b2 = new BagOfMoney(14, 3, 0, 0);

			Console.WriteLine(b1);
			Console.WriteLine(b2);

			// Test our newly overloaded + operator
			BagOfMoney b3 = b1 + b2;
			Console.WriteLine(b3);

			// Test out adding bags and ints
			BagOfMoney b4 = b3 + 22;
			//b4 = 19 + b4; // Order matters!
			Console.WriteLine(b4);

			// Test out ++
			b4++;
			++b4;
			Console.WriteLine(b4);

			// Test out casting
			int totalCopper = (int)b4;
			Console.WriteLine("Total copper: " + totalCopper);
		}

		
	}

}
