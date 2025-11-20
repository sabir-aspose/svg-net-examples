using System;
using Aspose.Svg;          // Namespace that contains the Url class

class Program
{
    static void Main()
    {
        // 1. Create a Url object from an absolute URL string
        Url absoluteUrl = new Url("https://example.com/docs/page.html?lang=en#section2");

        // 2. Read the full URL via the Href property
        Console.WriteLine("Original Href : " + absoluteUrl.Href);
        // Output: https://example.com/docs/page.html?lang=en#section2

        // 3. Change the whole URL by assigning a new string to Href
        absoluteUrl.Href = "https://example.org/newpath/index.svg";

        // 4. Verify that the Url object now reflects the new address
        Console.WriteLine("Updated Href  : " + absoluteUrl.Href);
        // Output: https://example.org/newpath/index.svg

        // 5. (Optional) Access other parts of the URL after the change
        Console.WriteLine("Host   : " + absoluteUrl.Host);      // example.org
        Console.WriteLine("Path   : " + absoluteUrl.Pathname); // /newpath/index.svg
    }
}
