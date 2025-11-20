using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new SVG document
        var svg = new SVGDocument();

        // 2️⃣ Define a simple <filter> element with id="myBlur"
        svg.RootElement.AddFilter(filter =>
        {
            // set the filter's id attribute (generic attribute setter)
            filter.Attribute("id", "myBlur");
            // (normally you would add filter primitives here, e.g. feGaussianBlur)
        });

        // 3️⃣ Add a rectangle and apply the filter by referencing its id
        svg.RootElement.Rect(rect => rect
            .X(20).Y(20).Width(160).Height(80)   // geometry
            .Fill("orange")                     // fill colour
            .Filter(fb => fb.FilterId("myBlur")) // <-- use the extension
        );

        // 4️⃣ Save the SVG
        svg.Save("filtered_rect.svg");
    }
}
