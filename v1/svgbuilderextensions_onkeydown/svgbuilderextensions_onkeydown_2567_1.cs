using Aspose.Svg;
using Aspose.Svg.Builder;   // contains the extension methods

// Create a rectangle builder (any ISVGElementBuilder works)
var rectBuilder = new SvgRectBuilder()
    // Set the onkeydown attribute – the JavaScript will be executed on a key press
    .OnKeyDown("alert('Key down on the rectangle!');");

// Build the SVG element (the Build() method is part of the standard element builders)
var rectElement = rectBuilder.Build();

// ---------------------------------------------------------------------
// The rest of the code (document creation, adding the element, saving)
// is the usual Aspose.SVG workflow and is shown only for completeness.
// ---------------------------------------------------------------------
var doc = new SvgDocument();               // creates an empty SVG document
doc.RootElement.AppendChild(rectElement); // puts the rectangle into <svg>
doc.Save("rectangle-with-keydown.svg");    // writes the file
