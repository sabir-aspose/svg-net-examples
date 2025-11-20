using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

namespace SvgEventDemo
{
    class Program
    {
        static void Main()
        {
            // 1. Load (or create) an SVG document.
            var doc = new SvgDocument();

            // 2. Create a <rect> element inside the document.
            var rect = doc.CreateElement("rect");
            doc.RootElement.AppendChild(rect);

            // 3. Obtain a builder for the rectangle.
            //    The builder returned by CreateBuilder implements many
            //    attribute‑setter interfaces, including IGraphicalEventAttributeSetter.
            var rectBuilder = doc.CreateBuilder(rect);

            // 4. Cast the generic builder to IGraphicalEventAttributeSetter
            //    to prove that the builder can handle graphical event attributes.
            if (rectBuilder is IGraphicalEventAttributeSetter eventSetter)
            {
                // Here you would call the concrete method that sets an event attribute,
                // e.g. eventSetter.SetOnClick("myJsFunction()");
                // (The exact method name is not listed in the retrieved documentation.)
                Console.WriteLine("Rectangle builder supports graphical event attributes.");
            }
            else
            {
                Console.WriteLine("Builder does not implement IGraphicalEventAttributeSetter.");
            }

            // 5. (Optional) Save the SVG to verify the result.
            doc.Save("output.svg");
        }
    }
}
