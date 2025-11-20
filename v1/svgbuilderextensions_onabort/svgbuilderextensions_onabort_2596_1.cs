using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder classes and the extension methods

// Create a document builder – it implements ISVGElementBuilder & IDocumentEventAttributeSetter
var docBuilder = new SvgDocumentBuilder();

// Set the onabort attribute using the extension method
docBuilder.OnAbort("alert('SVG loading was aborted');");

// (Optional) add other content – e.g., a simple rectangle
docBuilder
    .AddRectangle()
    .WithWidth(200)
    .WithHeight(100)
    .WithFill("lightblue");

// Build the SVG document
SvgDocument svgDoc = docBuilder.Build();

// Save the result to a file
svgDoc.Save("AbortDemo.svg");
