using System;
using System.Linq;

int[] numbers = Console.ReadLine()
    .Split(' ', StringSplitOptions.RemoveEmptyEntries)
    .Select(int.Parse)
    .ToArray();

var even = numbers.Where(x => x % 2 == 0);

var odd = numbers.Where(x => x % 2 != 0);

Console.WriteLine(string.Join(" ", even.Concat(odd)));