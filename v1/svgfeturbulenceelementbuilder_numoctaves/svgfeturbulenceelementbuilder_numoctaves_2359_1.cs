using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Create a builder for the <feTurbulence> element
        var turbulenceBuilder = new SVGFETurbulenceElementBuilder()
                                   .NumOctaves(4);          // ← set 4 octaves

        // (Optional) you can chain other settings, e.g. base frequency or seed
        // turbulenceBuilder.BaseFrequency(0.02f).Seed(10);

        // Build the element – the Build() method is part of the builder API
        // (the exact method name is not shown in the provided docs, but a typical
        //  usage pattern is shown here for illustration)
        SVGFETurbulenceElement turbulence = turbulenceBuilder.Build();

        // Verify the value that was set
        int octaves = turbulence.NumOctaves.BaseVal;   // SVGAnimatedInteger
        System.Console.WriteLine($"numOctaves = {octaves}");
    }
}
