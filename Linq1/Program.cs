using ASSLINQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
namespace Linq1
{
    internal class Program
    {
        static void Main(string[] args)
        {


            #region 1


            //var Outofstock = ListGenerators.ProductList.Where(p => p.UnitsInStock == 0);

            //foreach (var unit in Outofstock)
            //{
            //    Console.WriteLine(unit);
            //}

            #endregion

            #region 2
            //var inStockPriceMoreThan3 = ListGenerators.ProductList.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00M);

            //foreach (var p in inStockPriceMoreThan3)
            //    Console.WriteLine(p);
            #endregion

            #region 3
            //string[] Arr = { "zero", "one", "two", "three", "four", "five",
            //     "six", "seven", "eight", "nine" };

            //var shortNameDigits = Arr.Select((name, index) => new { Name = name, Value = index }).Where(x => x.Name.Length < x.Value);

            //foreach (var item in shortNameDigits)
            //    Console.WriteLine($"{item.Name} => {item.Value}");
            #endregion




            #region 1
            //var firstOutOfStock = ListGenerators.ProductList.First(p => p.UnitsInStock == 0);
            //Console.WriteLine(firstOutOfStock);
            #endregion


            #region 2

            var priceMoreThan1000 = ListGenerators.ProductList.FirstOrDefault(p => p.UnitPrice > 1000);

            if (priceMoreThan1000 != null)
                Console.WriteLine(priceMoreThan1000);
            else
                Console.WriteLine("No match found");


            #endregion

            #region 3
            int[] A = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var GreaterThan5 = A.Where(n => n > 5).Skip(1).First();

            Console.WriteLine(GreaterThan5);
            #endregion
        }
    }
}
