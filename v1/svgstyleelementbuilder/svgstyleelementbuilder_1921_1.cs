using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Build a <style> element
        var style = new SVGStyleElementBuilder()
                        .Type("text/css")                     // MIME type of the style sheet
                        .Media("screen")                      // optional media attribute
                        .AddComment("Demo style created with SVGStyleElementBuilder")
                        .AddRule(".red-text", "fill: red;")   // simple rule as a string
                        .Build(doc);                          // adds the element to the document

        // 3. Add a shape that uses the style (optional, just to show the effect)
        var rect = new SVGRectElementBuilder()
                        .X(10).Y(10).Width(100).Height(50)
                        .AddStyle(s => s.AddRule(".red-text", r => { })) // not required here
                        .Build(doc);

        // 4. Save the SVG file
        doc.Save("styled.svg");
    }
}
