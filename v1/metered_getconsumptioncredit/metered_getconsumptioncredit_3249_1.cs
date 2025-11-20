using System;
using Aspose.Svg;          // Namespace that contains the Metered class

class Program
{
    static void Main()
    {
        // 1️⃣  Set your metered license keys (public & private) – replace with your own keys.
        //    This call is required before any metered‑license information can be retrieved.
        Metered.SetMeteredKey("YOUR_PUBLIC_KEY", "YOUR_PRIVATE_KEY");

        // 2️⃣  (Optional) Verify that the library is correctly licensed.
        if (Metered.IsMeteredLicensed())
        {
            // 3️⃣  Retrieve the remaining consumption credit.
            decimal credit = Metered.GetConsumptionCredit();

            Console.WriteLine($"Current consumption credit: {credit}");
        }
        else
        {
            Console.WriteLine("Metered license not applied – running in evaluation mode.");
        }
    }
}
