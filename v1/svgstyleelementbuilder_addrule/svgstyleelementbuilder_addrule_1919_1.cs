using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Add a <style> element and define a CSS rule.
        doc.RootElement.AddStyle(style =>
        {
            // selector = "rect"
            style.AddRule("rect", rule =>
            {
                // add declarations to the rule
                rule.AddDeclaration("fill", "orange");
                rule.AddDeclaration("stroke", "black");
                rule.AddDeclaration("stroke-width", "2");
            });
        });

        // 3. Add a rectangle that will be styled by the rule above.
        doc.RootElement.AddRectangle(rect =>
        {
            rect.X(10).Y(10).Width(100).Height(60);
        });

        // 4. Save the SVG.
        doc.Save("styled.svg");
    }
}
