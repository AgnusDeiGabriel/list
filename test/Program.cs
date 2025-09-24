using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
class Program
{
    static void Main()
    {
        List<string> zanmi = new List<string>();
        zanmi.Add("kenny");
        zanmi.Add("Martine");
        zanmi.Add("lee");
        zanmi.Insert(0, "jean");
        zanmi[0] = "Rony";
        System.Console.WriteLine(zanmi.Count);
        if (zanmi.Contains("keno"))
        {
            System.Console.WriteLine("keno nan lis la!");
        }
        zanmi.Remove("jean");
        zanmi.RemoveAt(2);
        
        

        foreach (string non in zanmi)
        {
            System.Console.WriteLine(non);

        }
    }
}