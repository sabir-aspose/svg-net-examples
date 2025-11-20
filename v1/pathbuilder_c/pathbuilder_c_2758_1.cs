using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a fresh PathBuilder.
        var builder = new PathBuilder();

        // 2️⃣ Construct the path commands.
        //    Move to (10,10)
        builder.M(10, 10);
        //    Draw a line to (100,10)
        builder.L(100, 10);
        //    Draw a line to (100,100)
        builder.L(100, 100);
        //    Close the shape (equivalent to the SVG "Z" command)
        builder.Z();

        // 3️⃣ Get the final SVG path data string.
        string pathData = builder.Build();

        // 4️⃣ Use the path data in an SVG document (optional).
        var svgDoc = new SvgDocument();
        var path = new SvgPathElement { D = pathData };
        svgDoc.RootElement.AppendChild(path);

        // 5️⃣ Save the SVG (just to show that everything works).
        svgDoc.Save("example.svg");

        Console.WriteLine($"Generated path data: {pathData}");
    }
}
