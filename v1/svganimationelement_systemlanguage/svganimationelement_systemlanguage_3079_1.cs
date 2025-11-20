using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load an SVG that contains an <animate> element with a systemLanguage attribute
        // (e.g. <animate attributeName="opacity" from="0" to="1" dur="2s"
        //          systemLanguage="en, fr" repeatCount="indefinite"/>)
        var doc = new SVGDocument("animation.svg");

        // Find the first animation element in the document
        // (SVGDocument implements IEnumerable<SvgElement>, so we can use LINQ)
        var anim = doc.RootElement
                      .GetElementsByTagName("animate")
                      .FirstOrDefault() as SVGAnimationElement;

        if (anim == null)
        {
            Console.WriteLine("No <animate> element found.");
            return;
        }

        // The SystemLanguage property gives us an SVGStringList
        SVGStringList languages = anim.SystemLanguage;

        // Output the languages that the animation is limited to
        Console.WriteLine("systemLanguage values for this animation:");
        foreach (string lang in languages)
        {
            Console.WriteLine($"- {lang}");
        }
    }
}
