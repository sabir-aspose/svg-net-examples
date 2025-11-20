using System;
using Aspose.Svg;
using Aspose.Svg.Builder;   // contains IBaseAnimationElementBuilder and IAttributeSetter

class Program
{
    static void Main()
    {
        // Create a new SVG document (empty root <svg>)
        var svgDocument = new SvgDocument();

        // Obtain a concrete builder that implements IBaseAnimationElementBuilder.
        // In real code this could be AnimationElementBuilder, AnimateTransformBuilder, etc.
        // For the purpose of this minimal example we assume such a builder exists.
        IBaseAnimationElementBuilder animBuilder = svgDocument.CreateAnimationBuilder();

        // Set the required animation attributes using the inherited Attribute method
        animBuilder.Attribute("attributeName", "x");   // which attribute to animate
        animBuilder.Attribute("from", "0");           // start value
        animBuilder.Attribute("to", "200");           // end value
        animBuilder.Attribute("dur", "5s");           // duration

        // Append the built animation element to a target element (e.g., a <rect>)
        var rect = svgDocument.RootElement.AppendChild(new SvgRectElement());
        rect.AppendChild(animBuilder.Build()); // Build() returns the concrete SvgElement

        // Save the SVG file
        svgDocument.Save("animated_rect.svg");
    }
}
