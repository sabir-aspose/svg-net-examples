using System;
using Aspose.Svg;          // Namespace that contains Metered

class Program
{
    static void Main()
    {
        // 1️⃣  Set the metered license keys (replace with your real keys)
        var metered = new Metered();
        metered.SetMeteredKey(
            publicKey:  "YOUR_PUBLIC_KEY",
            privateKey: "YOUR_PRIVATE_KEY");

        // 2️⃣  Check whether the metered license is active
        bool licensed = Metered.IsMeteredLicensed();

        // 3️⃣  Report the result
        Console.WriteLine(
            licensed
                ? "Metered license is active."
                : "Metered license NOT active – running in evaluation mode.");
    }
}
