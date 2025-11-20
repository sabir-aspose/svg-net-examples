using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Attributes;

namespace AsposeSvgDemo
{
    // 1️⃣ Helper that wraps an SVG element
    public class MySvgElement
    {
        private readonly SvgElement _element;

        public MySvgElement(SvgElement element) => _element = element;

        // 2️⃣ Property that can be set to null – marked with DOMNullableAttribute
        [DOMNullable]                     // <-- tells Aspose.SVG the value may be null
        public SvgElement? LinkedElement { get; set; }
    }

    class Program
    {
        static void Main()
        {
            // 3️⃣ Load a tiny SVG document
            var svgDoc = new SVGDocument();
            var rect = (SvgRect)svgDoc.CreateElement("rect");
            rect.SetAttribute("width", "100");
            rect.SetAttribute("height", "50");
            rect.SetAttribute("fill", "steelblue");
            svgDoc.RootElement.AppendChild(rect);

            // Wrap the rectangle with our helper class
            var wrapper = new MySvgElement(rect)
            {
                // Initially we link the rectangle to itself
                LinkedElement = rect
            };

            Console.WriteLine("LinkedElement before clearing: " + wrapper.LinkedElement?.NodeName);

            // Clear the reference – allowed because of [DOMNullable]
            wrapper.LinkedElement = null;

            Console.WriteLine("LinkedElement after clearing: " + (wrapper.LinkedElement == null
                ? "null"
                : wrapper.LinkedElement.NodeName));
        }
    }
}
