using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace linq2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1
            //var firstOutOfStock = ListGenerator.ProductList.First(p => p.UnitsInStock == 0);
            #endregion
            #region 2

            //var expensiveProduct = ListGenerator.ProductList.FirstOrDefault(p => p.UnitPrice > 1000);

            #endregion
            #region 3

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };


            //var secondNumber = Arr.Where(n => n > 5).Skip(1).First();
            #endregion
            #region Aggregate Operators1.2.3
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var oddCount = Arr.Count(n => n % 2 != 0);
            //var customersWithOrderCount = ListGenerator.CustomerList.Select(c => new { 
            //    c.CustomerID, OrderCount = c.Orders.Length
            //});
            //var categoriesWithProductCount = ListGenerator.ProductList.GroupBy(p => p.Category).Select(g => new 
            //{ 
            //    Category = g.Key, ProductCount = g.Count()
            //});

            #endregion
            string filePath = "dictionary_english.txt";
            string[] words = System.IO.File.ReadAllLines(filePath);

            #region Aggregate Operators4,5,6,7,8,9,10,11,12,13,14

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var sum = Arr.Sum();
            ////5
            //var totalChars = words.Sum(w => w.Length);
            ////6
            //var shortestLength = words.Min(w => w.Length);
            ////7
            //var longestLength = words.Max(w => w.Length);
            ////8
            //var averageLength = words.Average(w => w.Length);
            ////9
            //var totalUnitsInStock = ListGenerator.ProductList.GroupBy(p => p.Category).Select(g => new 
            //{ Category = g.Key, TotalUnits = g.Sum(p => p.UnitsInStock) });
            ////10
            //var cheapestPriceByCategory = ListGenerator.ProductList.GroupBy(p => p.Category).Select(g => new { 
            //    Category = g.Key, CheapestPrice = g.Min(p => p.UnitPrice) });
            ////11
            //var cheapestProducts = from p in ListGenerator.ProductList group p by p.Category into g let minPrice = g.Min(p => p.UnitPrice) select new {
            //    Category = g.Key, CheapestProducts = g.Where(p => p.UnitPrice == minPrice) };
            ////12
            //var mostExpensivePriceByCategory = ListGenerator.ProductList.GroupBy(p => p.Category).Select(g => new 
            //{ Category = g.Key, MostExpensivePrice = g.Max(p => p.UnitPrice) });
            ////13
            //var mostExpensiveProducts = from p in ListGenerator.ProductList group p by p.Category into g let maxPrice = g.Max(p => p.UnitPrice) select new {
            //    Category = g.Key,
            //    MostExpensiveProducts = g.Where(p => p.UnitPrice == maxPrice) };
            ////14
            //var averagePriceByCategory = ListGenerator.ProductList.GroupBy(p => p.Category).Select(g => new 
            //{ Category = g.Key, AveragePrice = g.Average(p => p.UnitPrice) });
            #endregion

            #region Set Operators1:5
            ////1
            //var uniqueCategories = ListGenerator.ProductList.Select(p => p.Category).Distinct();
            ////2
            //var productFirstLetters = ListGenerator.ProductList.Select(p => p.ProductName.First());
            //var customerFirstLetters = ListGenerator.CustomerList.Select(c => c.CompanyName.First());
            //var uniqueFirstLetters = productFirstLetters.Union(customerFirstLetters);
            ////3
            //var commonFirstLetters = ListGenerator.ProductList.Select(p => p.ProductName.First()).Intersect(ListGenerator.CustomerList.
            //    Select(c => c.CompanyName.First()));

            ////4
            //var uniqueToProducts = ListGenerator.ProductList.Select(p => p.ProductName.First()).Except(ListGenerator.CustomerList
            //    .Select(c => c.CompanyName.First()));
            ////5
            //var productLastThree = ListGenerator.ProductList.Select(p => p.ProductName.Length >= 3 ? p.ProductName.Substring(p.ProductName.Length - 3) : p.ProductName);


            //var customerLastThree = ListGenerator.CustomerList.Select(c => c.CompanyName.Length >= 3 ? c.CompanyName.Substring(c.CompanyName.Length - 3) : c.CompanyName);


            //var combinedLastThree = productLastThree.Concat(customerLastThree);
            #endregion

            #region Partitioning Operators 1:5
            ////1
            //var waOrders = ListGenerator.CustomerList!.
            //    Where(c => c.Region == "WA").SelectMany(c => c.Orders!).Take(3);
            ////2
            //var waOrdersSkipped = ListGenerator.CustomerList!.
            //    Where(c => c.Region == "WA").SelectMany(c => c.Orders!).Skip(2);
            ////3
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbers.TakeWhile((n, index) => n >= index);
            ////4
            //int[] num = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var res = num.SkipWhile(n => n % 3 != 0);
            ////5
            //int[] number = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var results= number.SkipWhile((n, index) => n >= index);
            #endregion

            #region Quantifiers
            ////1
            //var containsEi = words.Any(w => w.Contains("ei"));
            ////2
            //var outOfStockCategories = ListGenerator.ProductList!.
            //    GroupBy(p => p.Category).Where(g => g.Any(p => p.UnitsInStock == 0));
            ////3
            //var allInStockCategories = ListGenerator.ProductList!.
            //    GroupBy(p => p.Category).Where(g => g.All(p => p.UnitsInStock > 0));
            
            #endregion
        }
    }
}
