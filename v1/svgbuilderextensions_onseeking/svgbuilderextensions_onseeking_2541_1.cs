using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the extension methods
using Aspose.Svg.Dom.Svg;          // SVG DOM classes (e.g., SvgDocument)

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SvgDocument();

        // 2. Build a <video> element (any media element that supports seeking)
        //    The concrete builder type implements ISVGElementBuilder &
        //    IGlobalEventAttributeSetter, so the extension method is available.
        var videoBuilder = new SvgVideoElementBuilder()
            .Width("640")
            .Height("360")
            .Href("sample.mp4")                     // source file
            .OnSeeking("onSeekStart(event)");       // <-- set the onseeking attribute

        // 3. Append the built element to the document root
        doc.RootElement.AppendChild(videoBuilder.Build());

        // 4. (Optional) Save the SVG to a file to see the generated markup
        doc.Save("video_with_onseeking.svg");
    }
}

/* JavaScript that would be referenced by the SVG (for illustration only):
   <script type="text/ecmascript"><![CDATA[
       function onSeekStart(evt) {
           console.log('Seek operation started at: ' + evt.target.currentTime);
       }
   ]]></script>
*/
