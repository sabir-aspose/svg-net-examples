using System;
using Aspose.Svg.Net;
using Aspose.Svg.Net.MessageFilters;

namespace AsposeSvgFilterDemo
{
    // 1️⃣ Custom filter – you decide the matching logic
    public class HttpOnlyFilter : MessageFilter
    {
        public override bool Match(INetworkOperationContext context)
        {
            // The real INetworkOperationContext exposes the request URI.
            // Here we just illustrate the idea; replace with actual property.
            return context.RequestUri.Scheme.Equals("http", StringComparison.OrdinalIgnoreCase);
        }
    }

    class Program
    {
        static void Main()
        {
            // 2️⃣ Using the built‑in ProtocolMessageFilter
            // Accept only "http" and "https" protocols
            var protocolFilter = new ProtocolMessageFilter("http", "https");

            // 3️⃣ (Pseudo) network context – in real code you obtain this from Aspose.SVG
            INetworkOperationContext ctx = GetNetworkContext(); // placeholder

            // Apply the custom filter
            var customFilter = new HttpOnlyFilter();
            Console.WriteLine($"Custom filter match: {customFilter.Match(ctx)}");

            // Apply the built‑in protocol filter
            Console.WriteLine($"Protocol filter match: {protocolFilter.Match(ctx)}");
        }

        // Placeholder – in a real scenario Aspose.SVG creates the context
        static INetworkOperationContext GetNetworkContext()
        {
            // This method is only illustrative; replace with actual Aspose.SVG code
            throw new NotImplementedException("Obtain INetworkOperationContext from Aspose.SVG operations.");
        }
    }
}
