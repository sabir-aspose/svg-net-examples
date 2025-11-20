using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGAngle, SVGAnimatedAngle

class Program
{
    static void Main()
    {
        // Create an angle of 45 degrees
        SVGAngle angle = new SVGAngle();
        angle.Value = 45;               // set the numeric value
        angle.Unit = SVGAngleUnit.Deg;  // unit can be Deg, Rad, Grad, etc.

        // Wrap the angle in an SVGAnimatedAngle
        using (SVGAnimatedAngle animatedAngle = new SVGAnimatedAngle())
        {
            // Set the static (base) value
            animatedAngle.BaseVal = angle;

            // Read the current animated value (no animation → same as BaseVal)
            SVGAngle current = animatedAngle.AnimVal;

            Console.WriteLine($"Base angle : {animatedAngle.BaseVal.Value}{animatedAngle.BaseVal.Unit}");
            Console.WriteLine($"Anim angle : {current.Value}{current.Unit}");
            Console.WriteLine($"ToString() : {animatedAngle}");
        }
    }
}
