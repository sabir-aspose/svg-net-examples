using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

// Load an SVG that contains a <polygon> (with or without animation)
SVGDocument doc = new SVGDocument("sample.svg");

// Find the first <polygon> element in the document
SVGPolygonElement polygon = (SVGPolygonElement)doc.RootElement
                                            .GetElementsByTagName("polygon")[0];

// Get the animated points – this is the live list of coordinates
SVGPointList animatedPoints = polygon.AnimatedPoints;

// Print the coordinates to the console
foreach (var pt in animatedPoints)
{
    Console.WriteLine($"X = {pt.X}, Y = {pt.Y}");
}
