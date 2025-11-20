using System;
using Aspose.Svg.Builder;   // contains TimingValueBuilder

class Program
{
    static void Main()
    {
        // 1. Define a TimeSpan you want to use in an SVG timing attribute
        TimeSpan ts = new TimeSpan(hours: 0, minutes: 0, seconds: 2, milliseconds: 500); // 2.5 seconds

        // 2. Convert it to the SVG‑compatible string
        string svgTime = TimingValueBuilder.FormatTimeSpan(ts);

        // 3. Show the result (you could also assign it to an element’s attribute)
        Console.WriteLine($"TimeSpan  = {ts}");
        Console.WriteLine($"SVG timing = {svgTime}");

        // 4. (Optional) Use the formatted string when building a timing value
        //    Here we build a simple “begin” value that starts after the offset.
        var timing = new TimingValueBuilder()
                         .AddOffset(ts)   // Add the same TimeSpan as an offset
                         .Build();

        Console.WriteLine($"Built timing value = {timing}");
    }
}
