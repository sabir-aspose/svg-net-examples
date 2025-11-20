using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <pattern> element with a systemLanguage attribute.
        // Example SVG fragment:
        // <svg xmlns="http://www.w3.org/2000/svg">
        //   <defs>
        //     <pattern id="p1" systemLanguage="en fr">
        //       <rect width="10" height="10" fill="red"/>
        //     </pattern>
        //   </defs>
        // </svg>
        using (var document = new SVGDocument("sample.svg"))
        {
            // Find the first <pattern> element in the document.
            var pattern = document.GetElementsByTagName("pattern")[0] as SVGPatternElement;
            if (pattern == null)
            {
                Console.WriteLine("No <pattern> element found.");
                return;
            }

            // Access the SystemLanguage property – it returns an SVGStringList.
            SVGStringList languages = pattern.SystemLanguage;

            // The list may be empty if the attribute is not present.
            if (languages.Count == 0)
            {
                Console.WriteLine("<pattern> has no systemLanguage attribute.");
            }
            else
            {
                Console.WriteLine("<pattern> is intended for the following language(s):");
                foreach (var lang in languages)
                {
                    Console.WriteLine($"- {lang}");
                }
            }
        }
    }
}
