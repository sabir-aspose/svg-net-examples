using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

namespace SvgResourceHandlingDemo
{
    // 1️⃣  Derive from the abstract base class
    public class SimpleFileSystemHandler : ResourceHandler
    {
        private readonly string _targetFolder;

        public SimpleFileSystemHandler(string targetFolder)
        {
            _targetFolder = targetFolder;
            Directory.CreateDirectory(_targetFolder);
        }

        // 2️⃣  Save the resource to a file
        public override void HandleResource(Resource resource, ResourceHandlingContext context)
        {
            // Build a safe file name from the original URL (fallback to a GUID)
            string fileName = Path.GetFileName(resource.OriginalUrl?.AbsolutePath ?? $"{Guid.NewGuid()}.bin");
            string filePath = Path.Combine(_targetFolder, fileName);

            // Write the resource bytes to the file
            using (FileStream fs = File.Create(filePath))
            {
                resource.Save(fs, context);
            }

            // Remember where the resource will be located after processing
            resource.OutputUrl = new Uri(fileName, UriKind.Relative);
        }

        // 3️⃣  Return the reference that will be placed into the parent SVG
        public override string HandleResourceReference(Resource resource, ResourceHandlingContext context)
        {
            // The parent SVG will see a relative path like "Resources/image.png"
            return Path.Combine("Resources", resource.OutputUrl?.OriginalString ?? string.Empty);
        }
    }

    class Program
    {
        static void Main()
        {
            // Load an SVG that contains external resources (e.g. <image href="logo.png"/>)
            var svgDoc = new SvgDocument("input.svg");

            // Create the custom handler – resources will be stored in "Resources" sub‑folder
            var handler = new SimpleFileSystemHandler(Path.Combine(Directory.GetCurrentDirectory(), "Resources"));

            // Prepare save options and plug the handler in
            var saveOptions = new SvgSaveOptions();
            saveOptions.ResourceHandlers.Add(handler);   // <-- the handler is invoked automatically

            // Save the SVG; all external resources are processed by our handler
            svgDoc.Save("output.svg", saveOptions);
        }
    }
}
