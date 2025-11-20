using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains a graphics element
        //    (the <rect> below has systemLanguage="en fr").
        const string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>
            <rect id='myRect' x='10' y='10' width='180' height='80'
                  fill='orange' systemLanguage='en fr' />
        </svg>";

        using (var document = new SVGDocument())
        {
            document.LoadSvg(svgContent);

            // 2. Find the graphics element (a rectangle in this case)
            var rect = document.GetElementById("myRect") as SVGGraphicsElement;
            if (rect == null)
            {
                Console.WriteLine("Element not found or not a graphics element.");
                return;
            }

            // 3. Access the SystemLanguage property – it returns an SVGStringList
            SVGStringList languages = rect.SystemLanguage;

            // 4. Print the language tags (if any)
            if (languages.Count == 0)
                Console.WriteLine("No systemLanguage attribute defined.");
            else
            {
                Console.WriteLine("systemLanguage values for #myRect:");
                foreach (var lang in languages)
                {
                    Console.WriteLine($"  - {lang}");
                }
            }
        }
    }
}
