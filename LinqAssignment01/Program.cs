using static LinqAssignment01.ListGenerator;

namespace LinqAssignment01
{
	// Custom comparer used in the "Ordering Operators" section
	class CaseInsensitiveComparer : IComparer<string>
	{
		public int Compare(string? x, string? y)
			=> string.Compare(x, y, StringComparison.OrdinalIgnoreCase);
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
			RestrictionOperators();
			ElementOperators();
			AggregateOperators();
			OrderingOperators();
			TransformationOperators();
		}

		// ------------------------------------------------------------------
		static void RestrictionOperators()
		{
			Header("LINQ - Restriction Operators");

			Q("1. Products that are out of stock");
			var outOfStock = ProductsList.Where(p => p.UnitsInStock == 0);
			foreach (var p in outOfStock) Console.WriteLine(p);

			Q("2. Products in stock and cost more than 3.00 per unit");
			var inStockExpensive = ProductsList.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00M);
			foreach (var p in inStockExpensive) Console.WriteLine(p);

			Q("3. Digits whose name is shorter than their value");
			string[] arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
			// the index of each name equals the digit it represents
			var shortNames = arr.Where((name, digit) => name.Length < digit);
			foreach (var s in shortNames) Console.WriteLine(s);
		}

		// ------------------------------------------------------------------
		static void ElementOperators()
		{
			Header("LINQ - Element Operators");

			Q("1. First product out of stock");
			Console.WriteLine(ProductsList.First(p => p.UnitsInStock == 0));

			Q("2. First product whose price > 1000 (null if none)");
			var expensive = ProductsList.FirstOrDefault(p => p.UnitPrice > 1000);
			Console.WriteLine(expensive is null ? "null" : expensive.ToString());

			Q("3. Second number greater than 5");
			int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
			var second = arr.Where(n => n > 5).Skip(1).First();
			Console.WriteLine(second);
		}

		// ------------------------------------------------------------------
		static void AggregateOperators()
		{
			Header("LINQ - Aggregate Operators");
			int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

			Q("1. Number of odd numbers in the array");
			Console.WriteLine(arr.Count(n => n % 2 != 0));

			Q("2. Customers and how many orders each has");
			var custOrders = CustomersList.Select(c => new { c.CustomerID, c.CustomerName, OrdersCount = c.Orders.Length });
			foreach (var c in custOrders)
				Console.WriteLine($"{c.CustomerID} - {c.CustomerName}: {c.OrdersCount} orders");

			Q("3. Categories and how many products each has");
			var categories = ProductsList
				.GroupBy(p => p.Category)
				.Select(g => new { Category = g.Key, ProductCount = g.Count() });
			foreach (var c in categories)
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
		}

		// ------------------------------------------------------------------
		static void OrderingOperators()
		{
			Header("LINQ - Ordering Operators");

			string[] fruits = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
			string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

			Q("1. Products sorted by name");
			foreach (var p in ProductsList.OrderBy(p => p.ProductName)) Console.WriteLine(p);

			Q("2. Case-insensitive sort using a custom comparer");
			foreach (var w in fruits.OrderBy(w => w, new CaseInsensitiveComparer())) Console.WriteLine(w);

			Q("3. Products sorted by units in stock (highest to lowest)");
			foreach (var p in ProductsList.OrderByDescending(p => p.UnitsInStock)) Console.WriteLine(p);

			Q("4. Digits sorted by name length, then alphabetically");
			foreach (var d in digits.OrderBy(d => d.Length).ThenBy(d => d)) Console.WriteLine(d);

			Q("5. Words sorted by length, then case-insensitive");
			foreach (var w in fruits.OrderBy(w => w.Length).ThenBy(w => w, new CaseInsensitiveComparer()))
				Console.WriteLine(w);

			Q("6. Products sorted by category, then unit price (highest to lowest)");
			foreach (var p in ProductsList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice))
				Console.WriteLine(p);

			Q("7. Words sorted by length, then case-insensitive descending");
			foreach (var w in fruits.OrderBy(w => w.Length).ThenByDescending(w => w, new CaseInsensitiveComparer()))
				Console.WriteLine(w);

			Q("8. Digits whose second letter is 'i', in reverse of original order");
			var secondI = digits.Where(d => d.Length > 1 && d[1] == 'i').Reverse();
			foreach (var d in secondI) Console.WriteLine(d);
		}

		// ------------------------------------------------------------------
		static void TransformationOperators()
		{
			Header("LINQ - Transformation Operators");

			Q("1. Names of the products");
			foreach (var name in ProductsList.Select(p => p.ProductName)) Console.WriteLine(name);

			Q("2. Upper and lower case versions of each word (anonymous types)");
			string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
			var cases = words.Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() });
			foreach (var c in cases) Console.WriteLine($"Uppercase: {c.Upper}, Lowercase: {c.Lower}");

			Q("3. Product properties with UnitPrice renamed to Price");
			var prods = ProductsList.Select(p => new { p.ProductID, p.ProductName, Price = p.UnitPrice });
			foreach (var p in prods) Console.WriteLine($"ProductID:{p.ProductID}, ProductName:{p.ProductName}, Price:{p.Price}");

			Q("4. Does each number match its position in the array?");
			int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
			var matches = arr.Select((num, index) => new { Number = num, InPlace = num == index });
			Console.WriteLine("Number: In-place?");
			foreach (var m in matches) Console.WriteLine($"{m.Number}: {m.InPlace}");

			Q("5. Pairs where numberA < numberB");
			int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
			int[] numbersB = { 1, 3, 5, 7, 8 };
			var pairs = from a in numbersA
						from b in numbersB
						where a < b
						select new { a, b };
			Console.WriteLine("Pairs where a < b:");
			foreach (var pair in pairs) Console.WriteLine($"{pair.a} is less than {pair.b}");

			Q("6. Orders with total less than 500.00");
			var smallOrders = CustomersList.SelectMany(c => c.Orders).Where(o => o.Total < 500.00M);
			foreach (var o in smallOrders) Console.WriteLine(o);

			Q("7. Orders made in 1998 or later");
			var recentOrders = CustomersList.SelectMany(c => c.Orders).Where(o => o.OrderDate.Year >= 1998);
			foreach (var o in recentOrders) Console.WriteLine(o);
		}
	}
}
