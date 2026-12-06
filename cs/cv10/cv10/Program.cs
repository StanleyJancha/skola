// See https://aka.ms/new-console-template for more information

using cv10;
using cv10.comparers;

IntArray arr = new IntArray();

for (int i = 0; i < 10; i++)
{
    arr.Add(i);
}

// foreach (var VARIABLE in arr)
// {
//     Console.WriteLine(VARIABLE);
//     
// }

foreach (var i in arr.Multiply(7))
{
    Console.WriteLine(i);
}

Console.WriteLine("\n\n");


int[] tmp = {1,2,3,4,56,3,7,3};

Array.Sort(tmp,new Comparer0());

foreach (var i in tmp)
{
    Console.WriteLine(i);
}