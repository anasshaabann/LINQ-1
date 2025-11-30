using System.Runtime.Intrinsics.Arm;
using System.Threading;
using LINQ_1.Data;

namespace LINQ_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var ProductList = ListGenerator.ProductList;
            var CustomerList = ListGenerator.CustomerList;

            // LINQ_1 ASSIGNMENT

            #region LINQ - Restriction Operators
            #region Q1 ==> Find all products that are out of stock.
            /*
            var products = ProductList.Where(p => p.UnitsInStock == 0).ToList();
            Printer<Product>.Print(products);
            */
            #endregion

            #region Q2 ==> Find all products that are in stock and cost more than 3.00 per unit.
            /*
               var allproduct = ProductList.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3).ToList();
               Printer<Product>.Print(allproduct);
            */
            #endregion

            #region Q3 ==> Returns digits whose name is shorter than their value.
            /*
            String[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var output = Arr.Where((d, i) => d.Length < i).ToList();

            Printer<string>.Print(output);
            */
            #endregion
            #endregion

            #region LINQ - Ordering Operators

            #region Q1 ==> Sort a list of products by name
            /*
            var products = ProductList.OrderBy(p => p.ProductName).ToList();
            Printer<Product>.Print(products);
            */
            #endregion

            #region Q2 ==> Uses a custom comparer to do a case-insensitive sort of the words in an array.
            /*
            String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var words = Arr.OrderBy(w => w, StringComparer.OrdinalIgnoreCase).ToList();
            Printer<string>.Print(words);
            */
            #endregion

            #region Q3 ==> Sort a list of products by units in stock from highest to lowest.
            /*
            var products = ProductList.OrderByDescending(p => p.UnitsInStock).ToList();
            Printer<Product>.Print(products);
            */
            #endregion

            #region Q4 ==> Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
            /*
            string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};

            var result = Arr.OrderBy(d => d.Length).ThenBy(d => d).ToList();
            Printer<string>.Print(result);
            */
            #endregion

            #region Q5 ==> Sort first by-word length and then by a case-insensitive sort of the words in an array.
            /*
            String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var list_words = Arr.OrderBy(w => w.Length).ThenBy(w => w, StringComparer.OrdinalIgnoreCase).ToList();
            Printer<string>.Print(list_words);
            */
            #endregion

            #region Q6 ==> Sort a list of products, first by category, and then by unit price, from highest to lowest.
            /*
            var Orderd_prosucts = ProductList.OrderByDescending(p => p.Category)
                                             .ThenByDescending(p => p.UnitPrice)
                                             .ToList();

            Printer<Product>.Print(Orderd_prosucts);
            */
            #endregion

            #region Q7 ==> Sort first by-word length and then by a case-insensitive descending sort of the words in an array.
            /*
            String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var Result_Words = Arr.OrderByDescending(w => w.Length)
                            .ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase)
                            .ToList();

            Printer<string>.Print(Result_Words);
            */
            #endregion

            #region Q8 ==> Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            /*
            string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};

            var List_Result = Arr.Where(w => w[1] == 'i')
                            .Reverse()
                            .ToList();

            Printer<string>.Print(List_Result);
            */
            #endregion

            #endregion

            #region LINQ – Transformation Operators

            #region Q1 ==> Return a sequence of just the names of a list of products.
            /*
            var Prod_Names = ProductList.Select(p => p.ProductName).ToList();
            Printer<string>.Print(Prod_Names);
            */
            #endregion

            #region Q2 ==> Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types).
            /*
            String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            var Seq_Result = words.Select(x => new
            {
                Upper = x.ToUpper(),
                Lower = x.ToLower()
            });

            Printer<dynamic>.Print(Seq_Result);
            */
            #endregion

            #region Q3 ==> Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.
            /*
            var Seq_Result = ProductList.Select(p => new
            {
                Name = p.ProductName,
                Price = p.UnitPrice,
                p.UnitsInStock
            });

            Printer<dynamic>.Print(Seq_Result);
            */
            #endregion

            #region Q4 ==> Determine if the value of int in an array matches their position in the array.
            /*
            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var Det_Result = Arr.Select((n, i) => new
            {
                Number = n,
                MatchPosition = n == i
            });

            Printer<dynamic>.Print(Det_Result);
            */
            #endregion

            #region Q5 ==> Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.
            /*
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };

            var Result = from a in numbersA
                         from b in numbersB
                         where a < b
                         select new { a, b };

            Printer<dynamic>.Print(Result);
            */
            #endregion

            #region Q6 ==> Select all orders where the order total is less than 500.00.
            /*
            var Orders = CustomerList.SelectMany(c => c.Orders).Where(o => o.Total < 500).ToList();
            Printer<Order>.Print(Orders);
            */
            #endregion

            #region Q7 ==> Select all orders where the order was made in 1998 or later.
            /*
            var Orders = CustomerList.SelectMany(c => c.Orders)
                .Where(o => o.OrderDate <= new DateTime(year: 1998, 12, 30)).ToList();

            Printer<Order>.Print(Orders);
            */
            #endregion

            #endregion
        }
    }
}
