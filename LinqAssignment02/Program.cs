using static LinqAssignment02.ListGenerators;

namespace LinqAssignment02
{
	// Treats two words as equal when they are made of the same characters
	// (e.g. "from" and "form"). Surrounding spaces are ignored.
	class AnagramComparer : IEqualityComparer<string>
	{
		private static string Normalize(string s)
			=> new string(s.Trim().ToCharArray().OrderBy(c => c).ToArray());

		public bool Equals(string? x, string? y)
			=> Normalize(x ?? "") == Normalize(y ?? "");

		public int GetHashCode(string obj)
			=> Normalize(obj).GetHashCode();
	}

	internal class Program
	{
		static void Header(string title)
		{
			Console.WriteLine();
			Console.WriteLine(new string('=', 70));
			Console.WriteLine(title);
			Console.WriteLine(new string('=', 70));
		}

		static void Q(string title)
		{
			Console.WriteLine();
			Console.WriteLine($"--- {title}");
		}

		static void Main(string[] args)
		{
			ElementOperators();
			AggregateOperators();
			SetOperators();
			PartitioningOperators();
			Quantifiers();
			GroupingOperators();
		}

		// ------------------------------------------------------------------
		static void ElementOperators()
		{
			Header("LINQ - Element Operators");

			Q("1. First product out of stock");
			Console.WriteLine(ProductList.First(p => p.UnitsInStock == 0));

			Q("2. First product whose price > 1000 (null if none)");
			var expensive = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
			Console.WriteLine(expensive is null ? "null" : expensive.ToString());

			Q("3. Second number greater than 5");
			int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
			Console.WriteLine(arr.Where(n => n > 5).Skip(1).First());
		}

		// ------------------------------------------------------------------
		static void AggregateOperators()
		{
			Header("LINQ - Aggregate Operators");
			int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

			Q("1. Number of odd numbers in the array");
			Console.WriteLine(arr.Count(n => n % 2 != 0));

			Q("2. Customers and how many orders each has");
			foreach (var c in CustomerList.Select(c => new { c.CustomerID, c.CustomerName, OrdersCount = c.Orders.Length }))
				Console.WriteLine($"{c.CustomerID} - {c.CustomerName}: {c.OrdersCount} orders");

			Q("3. Categories and how many products each has");
			foreach (var c in ProductList.GroupBy(p => p.Category)
										 .Select(g => new { Category = g.Key, ProductCount = g.Count() }))
				Console.WriteLine($"{c.Category}: {c.ProductCount}");

			Q("4. Total of the numbers in the array");
			Console.WriteLine(arr.Sum());

			// Read dictionary_english.txt into an array of strings first
			string[] words = File.ReadAllLines("dictionary_english.txt");

			Q("5. Total number of characters of all words in dictionary_english.txt");
			Console.WriteLine(words.Sum(w => w.Length));

			Q("6. Length of the shortest word");
			Console.WriteLine(words.Min(w => w.Length));

			Q("7. Length of the longest word");
			Console.WriteLine(words.Max(w => w.Length));

			Q("8. Average length of the words");
			Console.WriteLine(words.Average(w => w.Length));

			Q("9. Total units in stock for each category");
			foreach (var g in ProductList.GroupBy(p => p.Category)
										 .Select(g => new { Category = g.Key, TotalUnits = g.Sum(p => p.UnitsInStock) }))
				Console.WriteLine($"{g.Category}: {g.TotalUnits}");

			Q("10. Cheapest price in each category");
			foreach (var g in ProductList.GroupBy(p => p.Category)
										 .Select(g => new { Category = g.Key, Cheapest = g.Min(p => p.UnitPrice) }))
				Console.WriteLine($"{g.Category}: {g.Cheapest}");

			Q("11. Products with the cheapest price in each category (using let)");
			var cheapest = from p in ProductList
						   group p by p.Category into g
						   let minPrice = g.Min(p => p.UnitPrice)
						   select new { Category = g.Key, Products = g.Where(p => p.UnitPrice == minPrice) };
			foreach (var g in cheapest)
			{
				Console.WriteLine(g.Category);
				foreach (var p in g.Products) Console.WriteLine($"   {p}");
			}

			Q("12. Most expensive price in each category");
			foreach (var g in ProductList.GroupBy(p => p.Category)
										 .Select(g => new { Category = g.Key, MostExpensive = g.Max(p => p.UnitPrice) }))
				Console.WriteLine($"{g.Category}: {g.MostExpensive}");

			Q("13. Products with the most expensive price in each category");
			var priciest = from p in ProductList
						   group p by p.Category into g
						   let maxPrice = g.Max(p => p.UnitPrice)
						   select new { Category = g.Key, Products = g.Where(p => p.UnitPrice == maxPrice) };
			foreach (var g in priciest)
			{
				Console.WriteLine(g.Category);
				foreach (var p in g.Products) Console.WriteLine($"   {p}");
			}

			Q("14. Average price of each category's products");
			foreach (var g in ProductList.GroupBy(p => p.Category)
										 .Select(g => new { Category = g.Key, AveragePrice = g.Average(p => p.UnitPrice) }))
				Console.WriteLine($"{g.Category}: {g.AveragePrice:F2}");
		}

		// ------------------------------------------------------------------
		static void SetOperators()
		{
			Header("LINQ - Set Operators");

			var productLetters = ProductList.Select(p => p.ProductName[0]);
			var customerLetters = CustomerList.Select(c => c.CustomerName[0]);

			Q("1. Unique category names");
			foreach (var c in ProductList.Select(p => p.Category).Distinct()) Console.WriteLine(c);

			Q("2. Unique first letters from product and customer names");
			Console.WriteLine(string.Join(", ", productLetters.Union(customerLetters)));

			Q("3. Common first letters of product and customer names");
			Console.WriteLine(string.Join(", ", productLetters.Intersect(customerLetters)));

			Q("4. First letters of product names that are not first letters of customer names");
			Console.WriteLine(string.Join(", ", productLetters.Except(customerLetters)));

			Q("5. Last three characters of every customer and product name (with duplicates)");
			var lastThree = CustomerList.Select(c => c.CustomerName)
								.Concat(ProductList.Select(p => p.ProductName))
								.Select(n => n.Length >= 3 ? n.Substring(n.Length - 3) : n);
			foreach (var s in lastThree) Console.WriteLine(s);
		}

		// ------------------------------------------------------------------
		static void PartitioningOperators()
		{
			Header("LINQ - Partitioning Operators");

			var waOrders = CustomerList.Where(c => c.Region == "WA").SelectMany(c => c.Orders);

			Q("1. First 3 orders from customers in Washington");
			foreach (var o in waOrders.Take(3)) Console.WriteLine(o);

			Q("2. All but the first 2 orders from customers in Washington");
			foreach (var o in waOrders.Skip(2)) Console.WriteLine(o);

			int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

			Q("3. Elements from the start until a number is less than its position");
			Console.WriteLine(string.Join(", ", numbers.TakeWhile((n, i) => n >= i)));

			Q("4. Elements starting from the first element divisible by 3");
			Console.WriteLine(string.Join(", ", numbers.SkipWhile(n => n % 3 != 0)));

			Q("5. Elements starting from the first element less than its position");
			Console.WriteLine(string.Join(", ", numbers.SkipWhile((n, i) => n >= i)));
		}

		// ------------------------------------------------------------------
		static void Quantifiers()
		{
			Header("LINQ - Quantifiers");

			Q("1. Does any word in dictionary_english.txt contain 'ei'?");
			string[] words = File.ReadAllLines("dictionary_english.txt");
			Console.WriteLine(words.Any(w => w.Contains("ei")));

			Q("2. Products grouped by category, only categories with at least one out-of-stock product");
			var someOut = ProductList.GroupBy(p => p.Category).Where(g => g.Any(p => p.UnitsInStock == 0));
			foreach (var g in someOut)
			{
				Console.WriteLine(g.Key);
				foreach (var p in g) Console.WriteLine($"   {p}");
			}

			Q("3. Products grouped by category, only categories with all products in stock");
			var allIn = ProductList.GroupBy(p => p.Category).Where(g => g.All(p => p.UnitsInStock > 0));
			foreach (var g in allIn)
			{
				Console.WriteLine(g.Key);
				foreach (var p in g) Console.WriteLine($"   {p}");
			}
		}

		// ------------------------------------------------------------------
		static void GroupingOperators()
		{
			Header("LINQ - Grouping Operators");

			Q("1. Numbers grouped by remainder when divided by 5");
			List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
			foreach (var g in numbers.GroupBy(n => n % 5).OrderBy(g => g.Key))
			{
				Console.WriteLine($"Numbers with a remainder of {g.Key} when divided by 5:");
				foreach (var n in g) Console.WriteLine(n);
			}

			Q("2. Dictionary words grouped by first letter (count + first 5 words per group)");
			string[] words = File.ReadAllLines("dictionary_english.txt");
			foreach (var g in words.GroupBy(w => w[0]).OrderBy(g => g.Key))
			{
				Console.WriteLine($"{g.Key} ({g.Count()} words): {string.Join(", ", g.Take(5))} ...");
			}

			Q("3. Group words made of the same characters (custom comparer)");
			string[] arr = { "from", "salt", "earn", " last", "near", "form" };
			foreach (var g in arr.GroupBy(w => w, new AnagramComparer()))
			{
				foreach (var w in g) Console.WriteLine(w);
				Console.WriteLine("...");
			}
		}
	}
}
