// Example: creating a header parameter and reading its value
using System;
using Aspose.Svg.Net.Headers;   // contains NameValueHeaderValue

class Program
{
    static void Main()
    {
        // Create a name/value pair – e.g. a charset parameter for a Content‑Type header
        NameValueHeaderValue charset = new NameValueHeaderValue
        {
            // Name is read‑only (always “charset” for this example)
            // The Name property is provided by the class; we set it via constructor or property if available.
            // Here we set the value only, because Name is already defined for the specific header type.
            Value = "utf-8"
        };

        // Output the name/value pair
        Console.WriteLine($"Parameter: {charset.Name} = {charset.Value}");

        // The same object can be added to a header that holds a collection of parameters,
        // for instance ContentDispositionHeaderValue.Parameters (not shown here).
    }
}
