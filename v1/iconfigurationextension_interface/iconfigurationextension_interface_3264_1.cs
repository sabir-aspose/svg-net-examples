using System;
using System.Collections;
using System.Collections.Generic;
using Aspose.Svg;

namespace SvgConfigDemo
{
    // 1️⃣  Simple implementation of IConfigurationExtension
    public class MyExtension : IConfigurationExtension
    {
        // internal storage for the key‑value pairs
        private readonly Dictionary<Type, object> _items = new();

        // Add a value (convenience method)
        public void Add<T>(T value) => _items[typeof(T)] = value;

        // IEnumerable implementation required by the interface
        public IEnumerator<KeyValuePair<Type, object>> GetEnumerator()
            => _items.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    class Program
    {
        static void Main()
        {
            // 2️⃣  Create the extension and put some data into it
            var ext = new MyExtension();
            ext.Add("Custom flag for SVG processing");   // string value
            ext.Add(42);                                 // int value

            // 3️⃣  Register the extension with Aspose.SVG
            Configuration.SetExtension(ext);

            // 4️⃣  Verify that the extension contains the items
            Console.WriteLine("Registered configuration extension items:");
            foreach (var kvp in ext)
            {
                Console.WriteLine($"  Key: {kvp.Key.Name}, Value: {kvp.Value}");
            }
        }
    }
}
