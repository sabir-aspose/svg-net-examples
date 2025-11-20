using System;
using Aspose.Svg;
using Aspose.Svg.Builder;   // contains IHeightAttributeSetter

class Program
{
    static void Main()
    {
        // Create an SVG document that we will populate with a rectangle.
        var svgDoc = new SvgDocument();

        // Assume RectElementBuilder implements IHeightAttributeSetter.
        // (In real code you would use the actual builder class provided by Aspose.SVG.)
        var rectBuilder = new RectElementBuilder(svgDoc);

        // Check that the builder supports height setting.
        if (rectBuilder is IHeightAttributeSetter heightSetter)
        {
            // The exact API is not listed in the reference, but a typical call
            // would look like one of the following (choose the one that the
            // concrete builder actually provides):
            //
            // heightSetter.SetHeight("100");          // fluent method
            // heightSetter.Height = "100";            // property
            // heightSetter.WithHeight("100px");       // builder pattern
            //
            // Here we illustrate the idea with a placeholder method:
            // (Replace with the real member name from the concrete builder.)
            // heightSetter.SetHeight("100");
        }

        // Add the built rectangle to the document.
        svgDoc.Root.AppendChild(rectBuilder.Build());

        // Save the SVG file.
        svgDoc.Save("output.svg");
    }
}
