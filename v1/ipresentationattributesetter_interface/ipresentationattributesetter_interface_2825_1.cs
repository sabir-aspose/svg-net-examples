using Aspose.Svg;
using Aspose.Svg.Builder;

public class PresentationAttributeDemo
{
    public void Run()
    {
        // Assume we have a concrete builder that creates a <rect> element.
        // (The exact factory method name is not shown in the documentation,
        //  but any builder that creates a graphical element will implement
        //  IPresentationAttributeSetter through ICompositeAttributeSetter.)
        var rectBuilder = /* obtain a rectangle builder instance */;

        // Check whether the builder supports presentation attributes.
        if (rectBuilder is IPresentationAttributeSetter presentationSetter)
        {
            // At this point you can call the presentation‑related methods
            // that are defined on the concrete builder (e.g., Fill(), Stroke(),
            // Opacity(), etc.). Those methods are not listed in the reference
            // snippet, so they are not shown here.
            //
            // Example (pseudo‑code, real method names depend on the concrete builder):
            // presentationSetter.Fill("red");
            // presentationSetter.Stroke("black", 2);
        }
    }
}
