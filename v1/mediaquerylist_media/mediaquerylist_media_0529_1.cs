using System;
using Aspose.Svg;
using Aspose.Svg.Window;

class Program
{
    static void Main()
    {
        // Load an SVG document (any SVG will do – the example does not depend on its content)
        using (Document doc = new Document("sample.svg"))
        {
            // Get the window associated with the document
            IWindow window = doc.DefaultView.Window;

            // Create a MediaQueryList for a media query we want to test
            MediaQueryList mql = window.MatchMedia("(max-width: 600px)");

            // Output the serialized query and the current match state
            Console.WriteLine($"Media query : {mql.Media}");
            Console.WriteLine($"Matches now : {mql.Matches}");
        }
    }
}
