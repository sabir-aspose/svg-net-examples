using Aspose.Svg;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Create a transform and set it to rotate 45° around (0,0).
        var rotateTransform = new SVGTransform();
        rotateTransform.SetRotate(45f, 0f, 0f);   // angle, cx, cy

        // 3. Read the angle that was stored in the transform.
        float storedAngle = rotateTransform.Angle;   // → 45

        // 4. Output the value (or use it in further calculations).
        System.Console.WriteLine($"Rotate transform angle = {storedAngle}°");

        // 5. (Optional) Apply the same transform as a skewY of 30°.
        var skewTransform = new SVGTransform();
        skewTransform.SetSkewY(30f);
        System.Console.WriteLine($"SkewY transform angle = {skewTransform.Angle}°");
    }
}
