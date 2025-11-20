using Aspose.Svg;               // core SVG classes
using Aspose.Svg.Builder;       // likely where SizingType lives

// Example placeholder – replace SizingType and its members with the real ones
var doc = new SvgDocument();
var rect = doc.CreateElement("rect");

// Suppose a builder method accepts a SizingType value:
var rectBuilder = new SvgElementBuilder(rect)
    .SetSizingType(SizingType.SomeValue)   // <-- actual enum member here
    .SetAttribute("width", 100)
    .SetAttribute("height", 50);

doc.Root.AppendChild(rectBuilder.Element);
doc.Save("output.svg");
