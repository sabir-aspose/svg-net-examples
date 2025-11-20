using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Net;          // contains the Url class

class Program
{
    static void Main()
    {
        // 1. Load the source SVG.
        var svgDoc = new SvgDocument("input.svg");

        // 2. Prepare save options and attach a resource‑handling callback.
        var saveOptions = new SvgSaveOptions();

        // The ResourceHandling class lets you inspect each resource.
        saveOptions.ResourceHandling = new ResourceHandling
        {
            // This delegate is called for every resource found in the SVG.
            OnResourceProcessed = (resource, ctx) =>
            {
                // 3. Read the original URL of the resource.
                Console.WriteLine($"Original URL: {resource.OriginalUrl}");

                // 4. (Optional) change where the resource will be written.
                //    Here we place it into a sub‑folder called "assets".
                var newUrl = new Url($"assets/{resource.Name}");
                resource.WithOutputUrl(newUrl);

                // Return the (possibly modified) resource.
                return resource;
            }
        };

        // 5. Save the SVG – the callback above will be invoked automatically.
        svgDoc.Save("output.svg", saveOptions);
    }
}
