using System;
using Aspose.Svg.Builder;   // contains the Target enum

class Program
{
    static void Main()
    {
        // Choose the browsing context for the link
        Target linkTarget = Target.Blank;   // open in a new tab/window

        // Convert the enum to the string that SVG expects
        string targetAttribute = linkTarget switch
        {
            Target.Self   => "_self",
            Target.Parent => "_parent",
            Target.Top    => "_top",
            Target.Blank  => "_blank",
            _ => "_self"
        };

        // Build a tiny SVG snippet that uses the target value
        string svg = $@"
<svg xmlns='http://www.w3.org/2000/svg' width='200' height='50'>
    <a href='https://www.example.com' target='{targetAttribute}'>
        <text x='10' y='30' font-family='Arial' font-size='16' fill='blue'>
            Click me (opens in new tab)
        </text>
    </a>
</svg>";

        Console.WriteLine(svg);
    }
}
