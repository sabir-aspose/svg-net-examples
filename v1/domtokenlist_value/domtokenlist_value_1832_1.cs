using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument("sample.svg");

        // Find the first <rect> element (any element works)
        var rect = doc.RootElement.GetElementsByTagName("rect")[0] as Element;

        // The ClassList property gives a live DOMTokenList for the "class" attribute
        DOMTokenList classList = rect.ClassList;

        // 1️⃣ Read the current raw value
        Console.WriteLine("Original class attribute: " + classList.Value);

        // 2️⃣ Add a new token using the dedicated method
        classList.Add("highlight");

        // 3️⃣ Verify the token was added
        Console.WriteLine("Contains 'highlight'? " + classList.Contains("highlight"));
        Console.WriteLine("Number of tokens: " + classList.Length);

        // 4️⃣ Replace the whole attribute via Value
        classList.Value = "selected primary";

        // 5️⃣ Show the updated tokens
        Console.WriteLine("New class attribute: " + classList.Value);
        Console.WriteLine("First token (indexer): " + classList[0]);

        // Save the modified SVG (optional)
        doc.Save("sample_modified.svg");
    }
}
