using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class ClipPathDemo
{
    static void Main()
    {
        // 1️⃣ Circle clip‑path:  radius 40 px, centre (80,80)
        string circleClip = new ClipPathBuilder()
                                .Circle(radius: 40, centerX: 80, centerY: 80, type: LengthType.Px)
                                .Build();

        // 2️⃣ Polygon clip‑path: triangle with points (10,10) (150,10) (80,120)
        string polygonClip = new ClipPathBuilder()
                                 .Polygon(10, 10, 150, 10, 80, 120)
                                 .Build();

        // 3️⃣ Reference an external <clipPath> element whose id is "myClip"
        string externalClip = new ClipPathBuilder()
                                  .ClipSourceId("myClip")
                                  .Build();

        // Output the generated CSS values
        Console.WriteLine("Circle clip‑path   : " + circleClip);
        Console.WriteLine("Polygon clip‑path  : " + polygonClip);
        Console.WriteLine("External clip‑path : " + externalClip);
    }
}
