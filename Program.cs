using System.Collections;
using System.Collections.Generic;

namespace LINQ_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ - Element Operators
            dynamic? result = ListGenerator.ProductList?.Where(P => P.UnitsInStock == 0).FirstOrDefault();
            Console.WriteLine(result);

            result = ListGenerator.ProductList?.Where(P => P.UnitPrice > 10.0M).FirstOrDefault();
            Console.WriteLine(result);

            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            result = Arr.Where(n => n > 5).ElementAtOrDefault(1);
            Console.WriteLine(result);


            #endregion
            #region LINQ - Aggregate Operators
            result = Arr.Where(E => E % 2 != 0).Count();
            Console.WriteLine(result);

            result = ListGenerator.CustomerList?
            .Select(c => new
            {
                Customer = c,
                OrdersCount = c.Orders?.Count()
            });
            foreach (var item in result)
            {
                Console.WriteLine($"{item.Customer} , Orders: {item.OrdersCount}");
            }



            result = ListGenerator.ProductList?.GroupBy(p => p.Category).Select
                (
                    G=> G.Count()
                );
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }

            result = Arr.Sum();
            Console.WriteLine(result);



            string[] words = File.ReadAllLines("dictionary_english.txt");
            result = words.Length;
            Console.WriteLine(result);

            string? shortestWord = words.OrderBy(w => w.Length).FirstOrDefault();
            result = shortestWord;
            Console.WriteLine(result);

            string? longestword = words.OrderBy(w => w.Length).LastOrDefault();
            result = longestword;
            Console.WriteLine(result);


            result = words.Average(w => w.Length);
            Console.WriteLine(result);


            result = ListGenerator.ProductList?.GroupBy(G => G.Category).Select
                (
                    G => G.Sum(P => P.UnitsInStock)
                );
            foreach (var item in result)    
                Console.WriteLine(item);


            result = ListGenerator.ProductList?.GroupBy(G => G.Category).Select
                (
                    G => new
                    {
                        Category = G.Key,
                        cheapestProduct = G.Min(P => P.UnitPrice)
                    }
                );
            foreach (var item in result)
                Console.WriteLine($"{item.Category} : {item.cheapestProduct}");



            result =    from p in ListGenerator.ProductList
                            group p by p.Category 
                            into g
                            let cheapestPrice = g.Min(x => x.UnitPrice)  
                            from prod in g
                            where prod.UnitPrice == cheapestPrice       
                            select new
                            {
                                Category = g.Key,
                                prod.ProductName,
                                prod.UnitPrice
                            };
            foreach (var item in result)
                Console.WriteLine($"{item.Category} : {item.ProductName} , {item.UnitPrice}");



            result = ListGenerator.ProductList?.GroupBy(G => G.Category).Select
                (
                    G => new
                    {
                        Category = G.Key,
                        averagePrice = G.Average(P => P.UnitPrice)
                    }
                );

            result = ListGenerator.ProductList
            .GroupBy(p => p.Category)
            .SelectMany(g =>
            {
                return g.Where(p => p.UnitPrice == g.Max(x => x.UnitPrice))
                        .Select(p => new
                        {
                            Category = g.Key,
                            p.ProductName,
                            p.UnitPrice
                        });
            });
            foreach (var item in result)
                Console.WriteLine($"{item.Category} : {item.ProductName} , {item.UnitPrice}");


            result = ListGenerator.ProductList?.GroupBy(G => G.Category).Select
                (
                    G => new
                    {
                        Category = G.Key,
                        mostExpensiveProduct = G.Max(P => P.UnitPrice)
                    }
                );
            foreach (var item in result)
                Console.WriteLine($"{item.Category} : {item.mostExpensiveProduct}");


            result = ListGenerator.ProductList?.GroupBy(G => G.Category).Select
                    (
                        G => new
                        {
                            Category = G.Key,
                            avgPrice = G.Average(P => P.UnitPrice)
                        }
                    );
            foreach (var item in result)
                Console.WriteLine($"{item.Category} : {item.avgPrice}");
            #endregion

            #region LINQ - Set Operators
            result = ListGenerator.ProductList?
                         .Select(P => P.Category ?? "unknown")
                         .Distinct();

            foreach (var item in result)
            {
                Console.WriteLine(item);
            }



            result = ListGenerator.ProductList?
            .Select(P => string.IsNullOrEmpty(P.ProductName) ? "unknown" : P.ProductName[0].ToString())
            .Union(ListGenerator.CustomerList?
            .Select(c => string.IsNullOrEmpty(c.CustomerName) ? "unknown" : c.CustomerName[0].ToString()));
            foreach (var item in result)
                Console.WriteLine(item);




            result = ListGenerator.ProductList?
            .Select(P => string.IsNullOrEmpty(P.ProductName) ? "unknown" : P.ProductName[0].ToString())
            .Intersect(ListGenerator.CustomerList?
            .Select(c => string.IsNullOrEmpty(c.CustomerName) ? "unknown" : c.CustomerName[0].ToString()));
            foreach (var item in result)
                Console.WriteLine(item);



            result = ListGenerator.ProductList?
            .Select(P => string.IsNullOrEmpty(P.ProductName) ? "unknown" : P.ProductName[0].ToString())
            .Except(ListGenerator.CustomerList?
            .Select(c => string.IsNullOrEmpty(c.CustomerName) ? "unknown" : c.CustomerName[0].ToString()));
            foreach (var item in result)
                Console.WriteLine(item);



             result = ListGenerator.ProductList
                .Select(p => new string(
                    (p.ProductName ?? "unknown")    
                    .TakeLast(3)                    
                    .ToArray()
                ))
                .Concat(
                    ListGenerator.CustomerList
                        .Select(c => new string(
                            (c.CustomerName ?? "unknown")
                            .TakeLast(3)
                            .ToArray()
                        ))
                );

            foreach (var item in result)
                Console.WriteLine(item);
            #endregion

            #region LINQ - Partitioning Operators
            result = ListGenerator.CustomerList?.Where(c => c.City == "Washington").Take(3);
            Console.WriteLine(result);


            result = ListGenerator.CustomerList?.Except(ListGenerator.CustomerList?.Where(c => c.City == "Washington").Skip(2) ?? Enumerable.Empty<Customer>());
            foreach (var item in result ?? Enumerable.Empty<Customer>())
                Console.WriteLine(item);



            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            result = numbers.TakeWhile((n, i) => n > i);
            foreach (var item in result ?? Enumerable.Empty<int>())
                Console.WriteLine(item);



            result = numbers.SkipWhile(n => n % 3 != 0);
            foreach (var item in result ?? Enumerable.Empty<int>())
                Console.WriteLine(item);





            result = numbers.SkipWhile((n, i) => n > i);
            foreach (var item in result ?? Enumerable.Empty<int>())
                Console.WriteLine(item);

            #endregion
            #region  LINQ - Quantifiers
            result  = words.Any(w => w.Contains("ei"));
            Console.WriteLine(result);

            result = ListGenerator.ProductList?.GroupBy(p => p.Category ).Where(g => g.Any( P=> P.UnitsInStock == 0)).Select(g => new
            {
                GroupName = g.Key?.ToString() ?? "unknwon",
                products = g
            });
            foreach (var item in result )
            { 
                Console.WriteLine(item.GroupName);
                foreach (var prod in item.products)
                {
                    Console.WriteLine($"\t {prod}");
                }
            }




            result = ListGenerator.ProductList?.GroupBy(p => p.Category).Where(g => g.All(P => P.UnitsInStock != 0)).Select(g => new
            {
                GroupName = g.Key?.ToString() ?? "unknwon",
                products = g
            });
            foreach (var item in result)
            {
                Console.WriteLine(item.GroupName);
                foreach (var prod in item.products)
                {
                    Console.WriteLine($"\t {prod}");
                }
            }
            #endregion
            #region LINQ – Grouping Operators
            List<int> numbersList = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };

            result = numbersList.GroupBy(n => n % 5).Select(g => new
            {
                Remainder = g.Key,
                Numbers = g
            });
            foreach (var item in result)
            {
                Console.WriteLine($"Numbers with a remainder of {item.Remainder} when divided by 5:");
                foreach (var n in item.Numbers)
                {
                    Console.WriteLine($"{n}");
                }
            }


            result = words.GroupBy(w => w[0]).Select(g => new
            {
                FirstLetter = g.Key,
                Words = g
            });
            // commented because it will print the hole english-dictionery.txt file
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Words that start with the letter '{item.FirstLetter}':");
            //    foreach (var w in item.Words)
            //    {
            //        Console.WriteLine($"{w}");
            //    }
            //}

            String[] Arr2 = { "from", "salt", "earn", "last", "near", "form" };
            result = Arr2.GroupBy(G => G, new CustomStringCompearer()).Select(g => new
            {
                Anagram = g.Key,
                Words = g
            });
            foreach (var item in result)
            {
                Console.WriteLine($"Anagram group: '{item.Anagram}'");
                foreach (var w in item.Words)
                {
                    Console.WriteLine($"\t{w}");
                }
            }
            #endregion
        }

    }
}
