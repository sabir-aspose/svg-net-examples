using System;
using Aspose.Svg;                         // core namespace
using Aspose.Svg.Net;                     // contains INetworkOperationContext
using Aspose.Svg.Net.MessageFilters;      // MessageFilter & ProtocolMessageFilter

// A very small stub that satisfies INetworkOperationContext.
// In real code the SVG engine supplies the actual implementation.
class DummyContext : INetworkOperationContext
{
    // The interface members are not needed for this demo,
    // so we leave the implementation empty.
}

class HttpOnlyFilter : ProtocolMessageFilter
{
    // Pass the protocol(s) we are interested in to the base ctor.
    public HttpOnlyFilter() : base("http", "https") { }

    // Override Match to add any extra logic if required.
    public override bool Match(INetworkOperationContext context)
    {
        // For the demo we simply rely on the base implementation,
        // which checks that the request protocol is one of the
        // strings supplied to the ctor ("http"/"https").
        return base.Match(context);
    }
}

class Program
{
    static void Main()
    {
        var filter = new HttpOnlyFilter();

        // The SVG engine would pass a real context; we use a dummy one.
        bool isMatch = filter.Match(new DummyContext());

        Console.WriteLine($"Does the request satisfy the filter? {isMatch}");
    }
}
