using System;
using Aspose.Svg;
using Aspose.Svg.Window;

class Program
{
    static void Main()
    {
        // 1. Create a window that loads an SVG document (any SVG will do)
        using (IWindow window = SvgDocument.Load("sample.svg").CreateWindow())
        {
            // 2. Create a MediaQueryList for a simple query, e.g. “(max-width: 600px)”
            MediaQueryList mq = window.MatchMedia("(max-width: 600px)");

            // 3. Show the initial state
            Console.WriteLine($"Initial matches: {mq.Matches}");

            // 4. Subscribe to the OnChange event
            mq.OnChange += (sender, e) =>
            {
                // This code runs each time the query result changes
                Console.WriteLine($"Media query changed – now matches: {mq.Matches}");
            };

            // 5. Force a layout change that could affect the query.
            //    (In a real scenario the window size would change; here we just resize.)
            window.Resize(500, 400);   // width < 600 → should fire OnChange
            window.Resize(800, 600);   // width > 600 → should fire OnChange again

            // Keep the console open long enough to see the output
            Console.ReadLine();
        }
    }
}
