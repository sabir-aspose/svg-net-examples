using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load a tiny SVG document (could also be a file path)
        const string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>
            <rect id='myRect' x='10' y='10' width='180' height='80' fill='orange'/>
        </svg>";

        // Parse the SVG string into a Document object
        Document doc = new Document(new System.IO.MemoryStream(
                                    System.Text.Encoding.UTF8.GetBytes(svgContent)));

        // 2. Retrieve the element whose id is "myRect"
        Element rect = doc.GetElementById("myRect");

        // 3. Read the current Id (should be "myRect")
        Console.WriteLine($"Original Id: {rect.Id}");

        // 4. Change the Id to a new value
        rect.Id = "myRenamedRect";

        // 5. Verify the change by looking it up with the new Id
        Element renamed = doc.GetElementById("myRenamedRect");
        Console.WriteLine($"Renamed Id: {renamed.Id}");

        // (Optional) Save the modified SVG to a file
        doc.Save("modified.svg");
    }
}
