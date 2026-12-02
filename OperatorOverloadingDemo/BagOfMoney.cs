// Chris Cascioli
// 12/2/26
// Simple class with overloaded operators

namespace OperatorOverloadingDemo
{
	internal class BagOfMoney
	{
		// Properties for various coinage
		public int Copper { get; set; }
		public int Silver { get; set; }
		public int Gold { get; set; }
		public int Platinum { get; set; }

		/// <summary>
		/// Creates an empty bag of money
		/// </summary>
		public BagOfMoney()
		{
			Copper = 0;
			Silver = 0;
			Gold = 0;
			Platinum = 0;
		}

		/// <summary>
		/// Creates a bag of money with specified coins
		/// </summary>
		/// <param name="copper">Amount of copper</param>
		/// <param name="silver">Amount of silver</param>
		/// <param name="gold">Amount of gold</param>
		/// <param name="platinum">Amount of platinum</param>
		public BagOfMoney(int copper, int silver, int gold, int platinum)
		{
			Copper = copper;
			Silver = silver;
			Gold = gold;
			Platinum = platinum;
		}

		/// <summary>
		/// String with coin totals
		/// </summary>
		/// <returns>String with coin totals</returns>
		public override string ToString()
		{
			return "Bag has:\n" +
				$"{Copper} copper\n" +
				$"{Silver} silver\n" +
				$"{Gold} gold\n" +
				$"{Platinum} platinum\n";
		}


		public static BagOfMoney operator +(BagOfMoney a, BagOfMoney b)
		{
			return new BagOfMoney(
				a.Copper + b.Copper,
				a.Silver + b.Silver,
				a.Gold + b.Gold,
				a.Platinum + b.Platinum);
		}

		public static BagOfMoney operator +(BagOfMoney a, int i)
		{
			return new BagOfMoney(
				a.Copper + i,
				a.Silver,
				a.Gold,
				a.Platinum);
		}

		public static BagOfMoney operator ++(BagOfMoney a)
		{
			return new BagOfMoney(
				a.Copper + 1,
				a.Silver,
				a.Gold,
				a.Platinum);
		}

		public static explicit operator int (BagOfMoney a)
		{
			return 
				a.Copper +
				a.Silver * 10 +
				a.Gold * 100 +
				a.Platinum * 1000;
		}


	}

	
}
