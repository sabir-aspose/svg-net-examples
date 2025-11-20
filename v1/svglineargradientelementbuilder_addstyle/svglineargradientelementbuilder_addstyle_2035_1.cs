using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var svg = new SVGDocument();

        // <defs> container for definitions (gradients, etc.)
        var defs = svg.Root.AddDefs();

        // Build a linear gradient with id="myGrad"
        defs.AddLinearGradient("myGrad")
            // Insert a <style> element inside the gradient
            .AddStyle(style =>
            {
                // Example: add a comment inside the <style> block
                style.AddComment("Gradient‑specific CSS can be placed here");
                // (You could also build CSS rules with RuleBuilder if needed)
            })
            // Define the colour stops of the gradient
            .AddStop(stop => stop.Offset("0%").StopColor("red"))
            .AddStop(stop => stop.Offset("100%").StopColor("blue"));

        // Use the gradient to fill a rectangle
        svg.Root.AddRect()
            .X(0).Y(0).Width(200).Height(200)
            .Fill("url(#myGrad)");

        // Save the SVG (optional)
        svg.Save("gradient.svg");
    }
}
