using System;
using Aspose.Svg;                 // Namespace that contains the Metered class

class Program
{
    static void Main()
    {
        // 1. Create the Metered helper
        var metered = new Metered();

        // 2. Register your public and private keys (replace with real keys)
        const string publicKey  = "YOUR_PUBLIC_KEY";
        const string privateKey = "YOUR_PRIVATE_KEY";
        metered.SetMeteredKey(publicKey, privateKey);

        // 3. Verify that the license is active
        bool licensed = Metered.IsMeteredLicensed();
        Console.WriteLine($"Metered license active: {licensed}");

        // 4. (Optional) Show consumption information
        if (licensed)
        {
            decimal quantity = Metered.GetConsumptionQuantity();   // processed file size
            Console.WriteLine($"Total SVG data processed: {quantity} bytes");
        }
    }
}
