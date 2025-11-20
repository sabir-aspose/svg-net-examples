using System;
using Aspose.Svg.Drawing;          // Color class lives here

class Program
{
    static void Main()
    {
        // 1️⃣ Start with a colour – here we build one from HSL (hue=0°, sat=0.8, light=0.5)
        Color original = Color.FromHsl(0f, 0.8f, 0.5f);

        // 2️⃣ Show its original saturation
        Console.WriteLine($"Original saturation: {original.GetSaturation():F2}");

        // 3️⃣ Create a copy with a different saturation (e.g., 0.2 → much less vivid)
        Color lessSaturated = original.WithSaturation(0.2f);

        // 4️⃣ Verify the new saturation value
        Console.WriteLine($"New saturation:      {lessSaturated.GetSaturation():F2}");

        // 5️⃣ (optional) you could now use `lessSaturated` to paint SVG elements, etc.
    }
}
