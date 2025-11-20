using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

class Program
{
    static void Main()
    {
        // 1️⃣ Load the source SVG that contains external resources.
        var svgDoc = new SVGDocument("input.svg");

        // 2️⃣ Create a handler that will write those resources into the folder "output/resources".
        var resourceHandler = new FileSystemResourceHandler("output/resources");

        // 3️⃣ Prepare save options and plug the handler into them.
        var saveOptions = new SvgSaveOptions();
        saveOptions.ResourceHandler = resourceHandler;   // <-- the only property we set

        // 4️⃣ Save the SVG. During the save operation Aspose.SVG will call
        //    resourceHandler.HandleResource for each external resource,
        //    and the files will appear in the folder we specified.
        svgDoc.Save("output/result.svg", saveOptions);
    }
}
