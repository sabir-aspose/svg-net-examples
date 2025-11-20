using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // for SVGFEConvolveMatrixElementBuilder
using Aspose.Svg.Filters;          // for SVGFilterElement and SVGFEConvolveMatrixElement

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new empty SVG document
        var doc = new SVGDocument();

        // 2️⃣ Create a <filter> element that will hold the primitive
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "sharpen");

        // 3️⃣ Build the <feConvolveMatrix> primitive
        //    Sharpening kernel:
        //    -1 -1 -1
        //    -1  9 -1
        //    -1 -1 -1
        var convolveBuilder = new SVGFEConvolveMatrixElementBuilder()
            .KernelMatrix(
                -1, -1, -1,
                -1,  9, -1,
                -1, -1, -1);

        // The builder returns the concrete element (SVGFEConvolveMatrixElement)
        var convolve = (SVGFEConvolveMatrixElement)convolveBuilder.Build();

        // 4️⃣ Attach the primitive to the filter and the filter to the document
        filter.AppendChild(convolve);
        doc.RootElement.AppendChild(filter);

        // 5️⃣ Read back the kernel matrix from the created element
        SVGAnimatedNumberList kernelList = convolve.KernelMatrix;

        Console.WriteLine("Kernel matrix values:");
        foreach (var num in kernelList.BaseVal)   // BaseVal holds the actual numbers
        {
            Console.Write($"{num} ");
        }
        // Output: -1 -1 -1 -1 9 -1 -1 -1 -1

        // (Optional) Save the SVG to see the filter in action
        // doc.Save("output.svg");
    }
}
