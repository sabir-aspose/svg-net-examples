using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Create a primitive CSS value that will hold a string (e.g. a font family)
        CSSPrimitiveValue cssValue = new CSSPrimitiveValue();

        // Set the string value – the first argument is the type of the string.
        // CSSPrimitiveValue.CSS_STRING is the constant that represents a plain string.
        cssValue.SetStringValue(CSSPrimitiveValue.CSS_STRING, "Arial, Helvetica, sans-serif");

        // Retrieve the raw string via GetStringValue (optional, just to show the API)
        string raw = cssValue.GetStringValue();
        Console.WriteLine("Raw string value: " + raw);

        // Use the overridden ToString() to get the full CSS text representation
        string cssText = cssValue.ToString();
        Console.WriteLine("CSSValue.ToString() output: " + cssText);
    }
}
