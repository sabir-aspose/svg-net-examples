using System;
using Aspose.Svg;               // Namespace that contains DOMNameAttribute

// 1. Create the attribute manually – normally the attribute would be
//    applied to a class/property, but we can instantiate it directly.
var domName = new DOMNameAttribute("svg");

// 2. Read the DOM name through the Name property.
Console.WriteLine($"The DOM name stored in the attribute is: {domName.Name}");
