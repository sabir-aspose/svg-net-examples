using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Attributes;

namespace SvgDemo
{
    // A simple custom DOM element that will expose a named property
    public class MyCustomElement : SvgElement
    {
        // The name that the DOM will use for the property
        [DOMName("myProp")]
        // Mark this method as the getter for the named property
        [DOMNamedPropertyGetter]
        public string GetMyProp()
        {
            // In a real scenario the value could be calculated,
            // read from an attribute, etc.
            return "Hello from MyCustomElement";
        }
    }

    class Program
    {
        static void Main()
        {
            // Create a new SVG document
            var doc = new SvgDocument();

            // Add our custom element to the document
            var custom = new MyCustomElement();
            doc.RootElement.AppendChild(custom);

            // The DOM engine can now retrieve the property by name.
            // (The actual call is performed internally by Aspose.SVG when
            // a script or API asks for the property; here we just show that
            // the element is part of the document.)
            Console.WriteLine("Custom element added to SVG document.");
        }
    }
}
