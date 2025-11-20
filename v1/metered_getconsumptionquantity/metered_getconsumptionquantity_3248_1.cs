using System;
using Aspose.Svg;          // <-- Aspose.Svg namespace

class Program
{
    static void Main()
    {
        // 1️⃣  Initialise the metered licence (replace with your keys)
        var metered = new Metered();
        metered.SetMeteredKey(
            publicKey:  "YOUR_PUBLIC_KEY",
            privateKey: "YOUR_PRIVATE_KEY");

        // 2️⃣  Check that the licence is recognised
        if (!Metered.IsMeteredLicensed())
        {
            Console.WriteLine("Metered licence not active.");
            return;
        }

        // -------------------------------------------------
        // Here you would load / render / manipulate SVG files.
        // For the demo we just simulate that work.
        // -------------------------------------------------

        // 3️⃣  Retrieve the consumption quantity (file‑size units)
        decimal consumption = Metered.GetConsumptionQuantity();

        Console.WriteLine($"Current consumption quantity: {consumption}");
    }
}
