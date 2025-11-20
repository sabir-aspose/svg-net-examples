using System.Drawing;               // for Color
using Aspose.Svg;                    // core SVG classes
using Aspose.Svg.Builder;            // builder extensions

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var svg = new SVGDocument();

        // Add a filter that contains an <feFlood> primitive.
        // The primitive’s flood‑color is set to CornflowerBlue.
        svg.RootElement()
           .AddFilter("myFilter", filter =>               // <filter id="myFilter">
               filter.AddFeFlood(flood =>                //   <feFlood …/>
                     flood
                         .FloodColor(Color.CornflowerBlue)   // flood-color="cornflowerblue"
                         .FloodOpacity(0.6)                  // optional: flood-opacity="0.6"
               )
           );

        // Save the SVG file
        svg.Save("output.svg");
    }
}
