using Aspose.Svg;
using Aspose.Svg.Builder;

// Example placeholder – replace with the actual method signature once known
var svg = new SVGDocument()
    .Root()
        .AddGroup(g => g
            // .TextAnchor(...);   // <-- use the real method here
            .AddText("Hello, world!", x: 50, y: 100))
    .Build();

svg.Save("output.svg");
