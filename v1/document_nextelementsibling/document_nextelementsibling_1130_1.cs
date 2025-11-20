using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1️⃣ Simple SVG with two sibling elements
        const string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
            <rect id='r1' x='10' y='10' width='50' height='50' fill='red'/>
            <circle id='c1' cx='100' cy='100' r='30' fill='blue'/>
        </svg>";

        // 2️⃣ Load the SVG into an Aspose.SVG Document
        using (var document = new Document(new System.IO.MemoryStream(System.Text.Encoding.UTF8.GetBytes(svgContent))))
        {
            // 3️⃣ Get the root <svg> element
            Element root = document.DocumentElement;               // <svg>

            // 4️⃣ First child element (<rect>)
            Element firstChild = root.FirstElementChild;           // <rect>

            // 5️⃣ Use NextElementSibling to obtain the following sibling (<circle>)
            Element nextSibling = firstChild.NextElementSibling;   // <circle> or null

            // 6️⃣ Output the result
            if (nextSibling != null)
                Console.WriteLine($"Next sibling tag: {nextSibling.NodeName}, id = {nextSibling.GetAttribute("id")}");
            else
                Console.WriteLine("No next element sibling found.");
        }
    }
}
