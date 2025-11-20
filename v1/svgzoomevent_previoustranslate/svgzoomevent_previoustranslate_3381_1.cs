using System;
using Aspose.Svg;
using Aspose.Svg.Events;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // -------------------------------------------------
        // Assume a zoom event has been raised and we have
        // an instance of SVGZoomEvent (the event system of
        // Aspose.SVG supplies this object to the handler).
        // -------------------------------------------------
        // The following code would normally be inside the
        // zoom‑event handler:
        void OnZoom(SVGZoomEvent zoomEvt)
        {
            // Get the translation that existed before the zoom
            SVGPoint prevTranslate = zoomEvt.PreviousTranslate;

            // The SVGPoint exposes X and Y coordinates
            Console.WriteLine($"Previous translate – X: {prevTranslate.X}, Y: {prevTranslate.Y}");

            // You can also read the previous scale if needed
            Console.WriteLine($"Previous scale: {zoomEvt.PreviousScale}");
        }

        // -----------------------------------------------------------------
        // For demonstration purposes we create a dummy zoom event.
        // In real code the event is supplied by the Aspose.SVG runtime.
        // -----------------------------------------------------------------
        // (The constructor is not documented here; the object would be
        // provided by the library when a user zooms the SVG.)
        // SVGZoomEvent dummyZoom = …;
        // OnZoom(dummyZoom);
    }
}
