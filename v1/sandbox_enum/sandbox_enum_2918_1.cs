using System;
using Aspose.Svg;                 // Namespace that contains the Sandbox enum

class Program
{
    static void Main()
    {
        // 1️⃣ Create a sandbox that blocks navigation.
        Sandbox sandbox = Sandbox.Navigation;          // only the Navigation flag is set

        // 2️⃣ Combine with other flags if needed (example: also block top‑level navigation)
        // sandbox |= Sandbox.TopLevelNavigation;      // uncomment when such a flag exists

        // 3️⃣ Show the numeric value (useful for debugging)
        Console.WriteLine($"Sandbox value: {(int)sandbox}");

        // 4️⃣ Test whether a particular restriction is active
        if (sandbox.HasFlag(Sandbox.Navigation))
        {
            Console.WriteLine("Navigation is blocked for this SVG.");
        }

        // 5️⃣ Pass the sandbox to a hypothetical load/render call
        // (the actual method name depends on the Aspose.SVG API you are using)
        // var loadOptions = new SvgLoadOptions { Sandbox = sandbox };
        // var document = SvgDocument.Load("untrusted.svg", loadOptions);
    }
}
