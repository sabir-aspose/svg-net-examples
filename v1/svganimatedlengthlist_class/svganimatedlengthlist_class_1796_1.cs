using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGLengthList, SVGAnimatedLengthList

class Program
{
    static void Main()
    {
        // 1. Create a length list: 5px, 10px, 15px
        var lengthList = new SVGLengthList();
        lengthList.Add(new SVGLength(5, UnitType.Px));
        lengthList.Add(new SVGLength(10, UnitType.Px));
        lengthList.Add(new SVGLength(15, UnitType.Px));

        // 2. Wrap it into an animated value
        var animatedLengths = new SVGAnimatedLengthList
        {
            BaseVal = lengthList          // set the static value
        };

        // 3. Read the base and animated values
        Console.WriteLine("Base value : " + animatedLengths.BaseVal);
        Console.WriteLine("Animated value : " + animatedLengths.AnimVal);

        // 4. Use ToString() – gives a short description of the whole object
        Console.WriteLine("Full object : " + animatedLengths.ToString());

        // (optional) clean up unmanaged resources
        animatedLengths.Dispose();
    }
}
