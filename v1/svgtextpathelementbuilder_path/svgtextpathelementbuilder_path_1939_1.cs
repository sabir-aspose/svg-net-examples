using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Keep a reference to the PathBuilder so we can read the final "d" string
        PathBuilder? pb = null;

        // Create a text‑path builder and configure its geometry
        var textPathBuilder = new SVGTextPathElementBuilder()
            .Path(builder =>
            {
                pb = builder;                     // capture the builder
                builder.AddPathSegment("M 10 20"); // move to (10,20)
                builder.Lr(100, 0);                // relative line 100 units to the right
                builder.AddPathSegment("Z");       // close the path
            });

        // The built path data string (optional – shows what was created)
        string pathData = pb?.Build() ?? string.Empty;
        System.Console.WriteLine($"Generated path data: {pathData}");

        // At this point you could add the builder to an SVG document,
        // e.g. document.Root.AppendChild(textPathBuilder.Build());
        // (building the full document is outside the scope of the shown API.)
    }
}
