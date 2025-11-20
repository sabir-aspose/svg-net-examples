using System;
using Aspose.Svg;                     // core namespace
using Aspose.Svg.Builder;            // for IConfigurationBuilder
using Aspose.Svg.Saving;             // optional – shows how the config can be used later

class Program
{
    static void Main()
    {
        // 1️⃣  Create a configuration with the default settings
        using (Configuration cfg = Configuration.Create())
        {
            // Example: tighten security – block scripts and forms
            cfg.Security = Sandbox.NoScripts | Sandbox.NoForms;
        }

        // 2️⃣  Create a configuration and enable diagnostics while building it
        using (Configuration cfgWithDiag = Configuration.Create(builder =>
        {
            // The builder exposes AddDiagnostics – we enable it here
            builder.AddDiagnostics(diag => diag.EnableAll());
        }))
        {
            // The configuration can now be supplied to other Aspose.SVG objects,
            // e.g. when saving a document with custom resource handling:
            var saveOpts = new SaveOptions
            {
                // (just to illustrate that the config is usable)
                ResourceHandlingOptions = new ResourceHandlingOptions()
            };

            // …use cfgWithDiag together with other Aspose.SVG APIs as needed
        }
    }
}
