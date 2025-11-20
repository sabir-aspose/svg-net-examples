using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // extension methods
using Aspose.Svg.Filters;          // filter‑related interfaces
using OneOf;                       // for OneOf<> parameters (already referenced by Aspose.Svg)

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new SVG document (builder root)
        var svg = new SvgDocument();

        // 2️⃣ Add a <filter> element and inside it add <feTurbulence>
        svg.RootElement.AddFilter(filter =>
        {
            // long overload – all attributes are supplied as parameters
            filter.AddFeTurbulence(
                baseFrequency: 0.04,          // OneOf<double,(double,double)>
                numOctaves: 3,                // int?
                seed: 0,                      // double?
                stitchTiles: null,            // StitchTiles?
                turbulenceType: null,         // TurbulenceType?
                in: null,                     // OneOf<string,FilterInput>
                result: "turb",               // string
                x: null, y: null,             // optional viewport attributes
                width: null, height: null,
                fill: null, stroke: null,
                id: "turbFilter",             // optional id for the primitive
                extend: null);                // no extra configuration
        });

        // 3️⃣ Use the filter on a rectangle
        svg.RootElement.AddRect(rect =>
        {
            rect.X(10).Y(10).Width(200).Height(100);
            rect.Fill("url(#turbFilter)");   // reference the filter result
        });

        // 4️⃣ Save the SVG
        svg.Save("turbulence.svg");
    }
}
