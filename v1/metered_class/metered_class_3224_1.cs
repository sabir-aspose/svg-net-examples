using System;
using Aspose.Svg;          // <-- required namespace

class Program
{
    static void Main()
    {
        // 1️⃣  Create the Metered helper (no arguments needed)
        var metered = new Metered();

        // 2️⃣  Register your public / private keys (replace with real values)
        string publicKey  = "YOUR_PUBLIC_KEY";
        string privateKey = "YOUR_PRIVATE_KEY";
        metered.SetMeteredKey(publicKey, privateKey);

        // 3️⃣  Verify that the library is now licensed
        bool licensed = Metered.IsMeteredLicensed();
        Console.WriteLine($"Metered licensed: {licensed}");

        // 4️⃣  (Optional) Show current consumption information
        Console.WriteLine($"Remaining credit (bytes): {Metered.GetConsumptionCredit()}");
        Console.WriteLine($"Consumed quantity (bytes): {Metered.GetConsumptionQuantity()}");

        // … place your normal Aspose.SVG rendering code here …
    }
}
