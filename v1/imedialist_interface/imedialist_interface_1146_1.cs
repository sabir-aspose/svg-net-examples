using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a style sheet with an @media rule.
        // (Any SVG with a <style> element will do – here we use a simple string.)
        const string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>
            <style type='text/css'>
                @media screen, print { rect { fill: red; } }
            </style>
            <rect width='100' height='100'/>
        </svg>";

        // Parse the SVG document.
        using (var document = new SVGDocument())
        {
            document.LoadSvg(svgContent);

            // The document may contain one or more style sheets.
            // Grab the first style sheet (there is only one in this example).
            var styleSheet = document.StyleSheets[0] as CSSStyleSheet;

            // The first rule is the @media rule.
            var mediaRule = styleSheet?.CssRules[0] as CSSMediaRule;
            if (mediaRule == null) return;

            // The Media property implements IMediaList.
            IMediaList mediaList = mediaRule.Media;

            // 1. Print the whole textual representation.
            Console.WriteLine($"MediaText: {mediaList.MediaText}");

            // 2. Show the number of media entries.
            Console.WriteLine($"Length: {mediaList.Length}");

            // 3. Access items by index.
            for (int i = 0; i < mediaList.Length; i++)
            {
                Console.WriteLine($"Item {i}: {mediaList[i]}");
            }

            // 4. Enumerate with foreach (thanks to IEnumerable<string>).
            Console.WriteLine("Enumerating:");
            foreach (string media in mediaList)
                Console.WriteLine($" - {media}");
        }
    }
}
