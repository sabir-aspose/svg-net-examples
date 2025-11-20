using System;
using Aspose.Svg;               // Namespace that contains Metered

class Program
{
    static void Main()
    {
        // 1️⃣ Create a Metered instance (required before calling SetMeteredKey)
        Metered metered = new Metered();

        // 2️⃣ Your license keys – replace with the values you received from Aspose
        string publicKey  = "YOUR_PUBLIC_KEY";
        string privateKey = "YOUR_PRIVATE_KEY";

        // 3️⃣ Register the keys with the library
        metered.SetMeteredKey(publicKey, privateKey);

        // Optional: verify that the license is now active
        if (Metered.IsMeteredLicensed())
        {
            Console.WriteLine("Metered license applied successfully.");
        }
        else
        {
            Console.WriteLine("License not applied – still in evaluation mode.");
        }

        // … continue with normal Aspose.SVG usage …
    }
}
