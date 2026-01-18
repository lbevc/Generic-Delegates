using System;
using System.Collections.Generic;
using System.Security.Principal;


class Program
{
    public static U Accumulate<T, U>(
        IEnumerable<T> collection,
        Func<T, U, U> aggregator,
        Predicate<T> match)
    {
        U total = default!;

        foreach (var item in collection)
        {
            if (match(item))
            {
                total = aggregator(item, total);
            }
        }

        return total;
    }

    static void Main(string[] args)
    {
        var accounts = new List<Account>
        {
            new Account("Eva", 100m),
            new Account("Ida", 200m),
            new SavingsAccount("Teo", 300m, 5m),
            new SavingsAccount("Edo", 400m, 5m)
        };

        decimal total = Accumulate<Account, decimal>(
            accounts,
            (a, sum) => a.Balance + sum,
            a => a.Balance > 200m
        );

        Console.WriteLine(total);
        Console.ReadKey();
    }
}
