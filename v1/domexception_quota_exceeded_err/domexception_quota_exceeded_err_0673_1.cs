using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // DOMException lives here

class QuotaExceededDemo
{
    static void Main()
    {
        try
        {
            // Simulate an operation that exceeds a quota.
            // In real code this could be a call that writes a huge SVG,
            // but for the demo we throw the exception ourselves.
            throw new DOMException("Quota exceeded while writing SVG");
        }
        catch (DOMException ex) when (ex.Code == DOMException.QUOTA_EXCEEDED_ERR)
        {
            Console.WriteLine($"Caught quota‑exceeded error (code {ex.Code}).");
            Console.WriteLine($"Message: {ex.Message}");
        }
        catch (DOMException ex)
        {
            // Other DOMException types
            Console.WriteLine($"DOMException (code {ex.Code}): {ex.Message}");
        }
    }
}
