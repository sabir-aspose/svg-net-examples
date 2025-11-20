using System;
using Aspose.Svg;          // Namespace that contains the Url class

class Program
{
    static void Main()
    {
        // Create two Url objects that represent the same absolute URI
        Url url1 = new Url("https://example.com/docs/page.svg#section1");
        Url url2 = new Url("https://example.com/docs/page.svg#section1");

        // A third Url that differs in the hash fragment
        Url url3 = new Url("https://example.com/docs/page.svg#section2");

        // Equality checks using Url.Equals
        bool eq12 = url1.Equals(url2);   // true – all components match
        bool eq13 = url1.Equals(url3);   // false – hash fragments differ

        Console.WriteLine($"url1 == url2 ? {eq12}");
        Console.WriteLine($"url1 == url3 ? {eq13}");

        // You can also compare through the object‑typed overload
        object obj = url2;
        Console.WriteLine($"url1.Equals((object)url2) ? {url1.Equals(obj)}");
    }
}
