using System;
using Aspose.Svg;                 // Root namespace
using Aspose.Svg.Builder;        // Contains ITransformAttributeSetter

namespace TransformAttributeDemo
{
    class Program
    {
        static void Main()
        {
            // 1. Create a builder that supports transform attributes.
            //    (SvgPathBuilder is just an example – any builder that implements
            //     ITransformAttributeSetter can be used.)
            var pathBuilder = new SvgPathBuilder();

            // 2. Verify that the builder implements the marker interface.
            if (pathBuilder is ITransformAttributeSetter setter)
            {
                // 3. Set the desired transform.
                //    The concrete builder (SvgPathBuilder) provides a method such as
                //    SetTransform(string) or Transform(string).  The exact name is not
                //    defined on the interface, so you call the method that the builder
                //    exposes.
                //
                //    Example (uncomment when the concrete method is known):
                //    setter.SetTransform("translate(50,100) rotate(45)");
                //
                //    For demonstration we simply output that the builder is ready.
                Console.WriteLine("Builder supports transform attributes.");
            }
            else
            {
                Console.WriteLine("The builder does not implement ITransformAttributeSetter.");
            }
        }
    }
}
