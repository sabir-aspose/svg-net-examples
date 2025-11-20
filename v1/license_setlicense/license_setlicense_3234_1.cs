using System;
using Aspose.Svg;          // Namespace that contains the License class

namespace SvgDemo
{
    class Program
    {
        static void Main()
        {
            // 1. Create a License object
            License license = new License();

            // 2. Apply the license file.
            //    The file can be a full path or just the file name (e.g., "MyLicense.lic").
            //    Aspose.SVG will look for it in the locations described above.
            license.SetLicense("MyLicense.lic");

            // From this point on you can use the Aspose.SVG API without evaluation restrictions.
            Console.WriteLine("Aspose.SVG is now licensed.");
        }
    }
}
