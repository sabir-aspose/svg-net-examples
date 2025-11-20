using System;
using Aspose.Svg;          // Namespace that contains the License class

namespace SvgDemo
{
    class Program
    {
        static void Main()
        {
            // 1️⃣ Create a License instance
            var license = new License();

            // 2️⃣ Load the license file.
            // The method searches in several locations (explicit path,
            // component folder, calling assembly folder, entry assembly folder,
            // embedded resources).  "MyLicense.lic" is the typical file name.
            license.SetLicense("MyLicense.lic");

            // From here on you can use the Aspose.SVG API without evaluation limits.
            Console.WriteLine("Aspose.SVG is now licensed.");
        }
    }
}
