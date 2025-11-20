using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Add a <filter> element to the root.
        //    The AddFilter extension receives a builder for the filter element.
        svgDoc.Root.AddFilter(filter =>
        {
            // 3. Inside the filter add a component‑transfer primitive.
            //    The builder returned by ComponentTransferFunction implements
            //    ITransferFunctionAttributeSetter, so we can set its attributes.
            filter.ComponentTransferFunction()
                  // 4. Set the type of the transfer function (linear in this case).
                  .Type(ComponentTransferType.Linear)
                  // 5. Set the intercept attribute to 0.3.
                  .Intercept(0.3);
        });

        // 6. Save the SVG (optional – just to see the result).
        svgDoc.Save("intercept-example.svg");
    }
}
