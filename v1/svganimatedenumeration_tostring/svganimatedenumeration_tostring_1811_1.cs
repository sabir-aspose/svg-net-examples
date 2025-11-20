using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.DataTypes;          // contains SVGAnimatedEnumeration

class Program
{
    static void Main()
    {
        // Load a tiny SVG that contains an animated enumeration attribute.
        // The <rect> element animates the “visibility” attribute (an enumeration).
        const string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>
            <rect id='box' x='10' y='10' width='80' height='80' fill='orange'>
                <animate attributeName='visibility' from='visible' to='hidden' dur='2s' repeatCount='indefinite'/>
            </rect>
        </svg>";

        // Parse the SVG document.
        using (SvgDocument doc = new SvgDocument())
        {
            doc.LoadSvg(svgContent);

            // Find the rectangle element.
            SvgElement rect = doc.GetElementById("box");

            // The Visibility property is of type SVGAnimatedEnumeration.
            // (The property name comes from the SVG DOM – it is exposed as a
            //  strongly‑typed SVGAnimatedEnumeration instance.)
            SVGAnimatedEnumeration visibility = rect.Visibility;

            // Convert the animated enumeration to a string.
            string visibilityText = visibility.ToString();

            Console.WriteLine("Current visibility value: " + visibilityText);
        }
    }
}
