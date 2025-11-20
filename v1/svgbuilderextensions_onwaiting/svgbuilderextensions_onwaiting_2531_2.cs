using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new Document();

        // 2. Build a <video> element and attach an onwaiting handler.
        //    The builder returned by AddElement implements
        //    ISVGElementBuilder and IGlobalEventAttributeSetter,
        //    so the OnWaiting extension can be used.
        var videoBuilder = svgDoc.RootElement()
                                 .AddElement("video")
                                 .OnWaiting("console.log('buffering – waiting for data');");

        // 3. Finalise the element and add it to the document.
        videoBuilder.Build();   // builds the <video> element and inserts it

        // 4. Save the resulting SVG.
        svgDoc.Save("output.svg");
    }
}
