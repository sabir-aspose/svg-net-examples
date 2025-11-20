using System;
using Aspose.Svg;          // Namespace that contains the License class

namespace SvgDemo
{
    class Program
    {
        static void Main()
        {
            // 1. Create a License instance
            var license = new License();

            // 2. Apply the license.
            // The method looks for "MyLicense.lic" in:
            //   • an explicit path you provide,
            //   • the folder that contains the Aspose.SVG assembly,
            //   • the folder of the calling assembly,
            //   • the entry (startup) assembly folder,
            //   • embedded resources of the calling assembly.
            license.SetLicense("MyLicense.lic");

            // From this point on you can use Aspose.SVG APIs without evaluation restrictions.
            Console.WriteLine("Aspose.SVG licensed successfully.");
        }
    }
}
