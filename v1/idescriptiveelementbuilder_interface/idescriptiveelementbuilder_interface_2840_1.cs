using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

namespace AsposeSvgDemo
{
    // 1️⃣  A very small concrete builder that implements the interface.
    // In real code you would use the builder supplied by Aspose.SVG
    // (e.g. SvgDocumentBuilder). Here we illustrate the idea only.
    public class SimpleDescriptiveBuilder : IDescriptiveElementBuilder
    {
        private readonly SvgDocument _doc;

        public SimpleDescriptiveBuilder()
        {
            _doc = new SvgDocument();
        }

        // Typical methods that a concrete builder would expose.
        // The names are illustrative – the real API provides similar calls.
        public SimpleDescriptiveBuilder Title(string text)
        {
            var title = _doc.CreateElement("title");
            title.TextContent = text;
            _doc.RootElement.AppendChild(title);
            return this;
        }

        public SimpleDescriptiveBuilder Desc(string text)
        {
            var desc = _doc.CreateElement("desc");
            desc.TextContent = text;
            _doc.RootElement.AppendChild(desc);
            return this;
        }

        // Returns the built document.
        public SvgDocument Build() => _doc;
    }

    class Program
    {
        static void Main()
        {
            // 2️⃣  Use the builder to add descriptive elements.
            var builder = new SimpleDescriptiveBuilder()
                              .Title("Sample SVG")
                              .Desc("A minimal SVG created with Aspose.SVG.");

            // 3️⃣  Get the document and save it.
            SvgDocument svg = builder.Build();
            svg.Save("sample.svg");

            Console.WriteLine("SVG with <title> and <desc> saved.");
        }
    }
}
