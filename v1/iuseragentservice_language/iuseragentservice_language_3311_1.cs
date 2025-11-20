using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Services;            // IUserAgentService and related types

class Program
{
    static void Main()
    {
        // Load an SVG file (any valid SVG will do)
        var doc = new SVGDocument("input.svg");

        // Obtain the user‑agent service that the document uses.
        // The Services collection implements the standard .NET GetService<T>() pattern.
        var userAgent = doc.Services.GetService<IUserAgentService>();

        // -------------------------------------------------
        // 1️⃣ Set the primary language for the user‑agent.
        // -------------------------------------------------
        userAgent.Language = "en-US";          // US English
        // userAgent.Language = "";            // unknown language

        // (Optional) you can also change other UA settings, e.g.:
        // userAgent.CharSet = "UTF-8";
        // userAgent.CSSEngineMode = CSSEngineMode.Standard;

        // Save the document – the language setting will be taken into
        // account when the SVG is rendered or when elements query
        // systemLanguage attributes.
        doc.Save("output.svg");

        Console.WriteLine($"User‑agent language set to: {userAgent.Language}");
    }
}
