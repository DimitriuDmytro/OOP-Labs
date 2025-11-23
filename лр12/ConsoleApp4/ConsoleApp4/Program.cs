using System;
using System.Collections.Generic;
using System.Linq;

namespace Task4
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class AuthorAttribute : Attribute
    {
        public string Name { get; }
        public AuthorAttribute(string name) => Name = name;
    }

    [Author("Petro")]
    public class StartUp
    {
        [Author("Stepan")]
        public static void Main()
        {
            string input;
            while ((input = Console.ReadLine()) != "End")
            {
                if (input == "reviewers")
                {
                    var types = typeof(StartUp).Assembly.GetTypes();
                    var authors = new HashSet<string>();

                    foreach (var t in types)
                    {
                        var classAttrs = t.GetCustomAttributes(typeof(AuthorAttribute), false)
                                          .Cast<AuthorAttribute>();
                        foreach (var a in classAttrs)
                            authors.Add(a.Name);

                        foreach (var m in t.GetMethods())
                        {
                            var methodAttrs = m.GetCustomAttributes(typeof(AuthorAttribute), false)
                                               .Cast<AuthorAttribute>();
                            foreach (var a in methodAttrs)
                                authors.Add(a.Name);
                        }
                    }

                    Console.WriteLine(string.Join(", ", authors));
                }
            }
        }
    }
}
