using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Window;

class PromptDemo
{
    static void Main()
    {
        // Load any SVG – the document gives us a browsing context.
        var doc = new SVGDocument("sample.svg");

        // Obtain the window object from the browsing context.
        IWindow window = doc.BrowsingContext.Window;

        // Show a prompt with a message and a default value.
        string? userInput = window.Prompt(
            "Enter your name:",          // message
            "John Doe");                 // default value (optional)

        // React to the result.
        if (userInput != null)
            window.Alert($"Hello, {userInput}!");
        else
            window.Alert("Prompt cancelled.");
    }
}
