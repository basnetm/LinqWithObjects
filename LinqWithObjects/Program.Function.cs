using System;
using System.Collections.Generic;
using System.Linq;

partial class Program
{
    public static void DeferredExecution(string[] names)
    {
        SectionTitle("Deferred execution");

        var query1 = names.Where(name => name.EndsWith("m"));

        var query2 = from name in names
                     where name.EndsWith("m")
                     select name;

        string[] result1 = query1.ToArray();
        List<string> result2 = query2.ToList();

        foreach (string name in query1)
        {
            Console.WriteLine(name);
            names[2] = "Jimmy";
        }
    }
}