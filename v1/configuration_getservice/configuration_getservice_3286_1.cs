using System;
using Aspose.Svg;
using Aspose.Svg.Services;   // contains the service interfaces

class Program
{
    static void Main()
    {
        // 1. Create a configuration instance (the entry point for the SVG engine)
        using (Configuration cfg = Configuration.Create())
        {
            // 2. Retrieve the user‑agent service (provides CSS, charset, etc.)
            IUserAgentService ua = cfg.GetService<IUserAgentService>();

            if (ua != null)
            {
                // 3. Change a setting – e.g. use the legacy CSS engine
                ua.CSSEngineMode = CSSEngineMode.Legacy;

                // 4. Show the current charset (just to prove we have the service)
                Console.WriteLine($"Current charset: {ua.CharSet}");
            }
            else
            {
                Console.WriteLine("User‑agent service not available.");
            }
        }
    }
}
