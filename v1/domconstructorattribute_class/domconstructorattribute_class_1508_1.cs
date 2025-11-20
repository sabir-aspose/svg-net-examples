using Aspose.Svg;
using Aspose.Svg.Dom.Attributes;

namespace MySvgDemo
{
    // Mark the public constructor as the W3C‑defined DOM constructor
    [DOMConstructorAttribute]
    public sealed class MyCustomCircle : SvgElement
    {
        // The attribute expects a parameter‑less (default) constructor.
        public MyCustomCircle() : base("circle")
        {
            // You could initialise default attributes here if you wish.
        }
    }

    class Program
    {
        static void Main()
        {
            // Instantiating the class works exactly like any other .NET type.
            var circle = new MyCustomCircle();

            // The object can now be used with the regular Aspose.SVG API.
            // (Further manipulation – e.g., adding to a document – is done
            //  with the normal SvgDocument methods, which are unrelated to
            //  DOMConstructorAttribute itself.)
        }
    }
}
