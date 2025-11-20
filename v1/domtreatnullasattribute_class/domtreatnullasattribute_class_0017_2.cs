using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Attributes;

namespace AsposeSvgDemo
{
    // 1️⃣ Declare a custom SVG element (inherits from SvgElement)
    public class MyRect : SvgRectElement
    {
        // 2️⃣ Apply DOMTreatNullAsAttribute – if Fill is null, use "none"
        [DOMTreatNullAsAttribute(typeof(string), "none")]
        public new string Fill
        {
            get => base.GetAttribute("fill");
            set => base.SetAttribute("fill", value);
        }
    }

    class Program
    {
        static void Main()
        {
            // 3️⃣ Create a new SVG document
            var doc = new SvgDocument();

            // 4️⃣ Add our custom rectangle – we do NOT set Fill (it stays null)
            var rect = new MyRect
            {
                X = 10, Y = 10,
                Width = 100, Height = 50
                // Fill is left null → attribute will supply "none"
            };
            doc.RootElement.AppendChild(rect);

            // 5️⃣ Save the SVG – the generated file will contain fill="none"
            doc.Save("output.svg");
            Console.WriteLine("SVG saved – rectangle uses fill=\"none\" when value is null.");
        }
    }
}
