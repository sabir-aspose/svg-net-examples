using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Builder;   // contains the extension methods
using Aspose.Svg.Filters;   // for the ColorMatrixOperation enum

// 1. Create a new SVG document.
var svgDoc = new SVGDocument();

// 2. Build a filter that reduces saturation to 30 %.
var filterBuilder = new SVGFilterElementBuilder()
    .AddFeColorMatrix(fe =>                     // ← Add <feColorMatrix>
        fe.TypeAndValues(ColorMatrixOperation.Saturate, 0.3) // type="saturate" values="0.3"
          .Result("desaturated"));            // optional result name

// 3. Attach the filter to the document’s <defs> section.
svgDoc.RootElement.AppendChild(filterBuilder.Build());

// 4. Create a rectangle that uses the filter.
var rectBuilder = new SVGRectElementBuilder()
    .X(10).Y(10).Width(180).Height(80)
    .Fill("orange")
    .Filter("url(#" + filterBuilder.Id + ")"); // reference the filter

svgDoc.RootElement.AppendChild(rectBuilder.Build());

// 5. Save the SVG.
svgDoc.Save("DesaturatedRect.svg");
