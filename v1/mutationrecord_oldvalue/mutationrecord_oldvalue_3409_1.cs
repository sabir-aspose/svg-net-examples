using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    static void Main()
    {
        // Load or create an SVG document
        SvgDocument doc = new SvgDocument();
        SvgElement circle = doc.CreateElement("circle") as SvgElement;
        circle.SetAttribute("fill", "red");          // initial attribute value
        doc.RootElement.AppendChild(circle);

        // Create an observer (the callback is optional for this demo)
        MutationObserver observer = new MutationObserver((records, obs) => { });

        // ----> In a real scenario you would call observer.Observe(...) here
        // to start watching `circle` for attribute changes and request old values.
        // The Observe method is part of the API but is not shown in the extracted docs,
        // so it is omitted from this minimal snippet.

        // Change an attribute – this generates a mutation record
        circle.SetAttribute("fill", "blue");

        // Retrieve the records that were queued
        IList<MutationRecord> records = observer.TakeRecords();

        // Examine each record and print the old value
        foreach (MutationRecord rec in records)
        {
            if (rec.Type == "attributes")
            {
                Console.WriteLine(
                    $"Attribute '{rec.AttributeName}' changed. Old value = '{rec.OldValue}'.");
            }
        }
    }
}
