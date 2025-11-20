using System;
using Aspose.Svg.Dom;          // DOM‑related classes
using Aspose.Svg;              // General Aspose.SVG namespace

class Program
{
    static void Main()
    {
        try
        {
            // Some Aspose.SVG operation that may fail because the node type is wrong.
            // (Replace this stub with a real call, e.g. inserting a <text> node where only
            //  element nodes are allowed.)
            PerformInvalidNodeOperation();
        }
        catch (DOMException ex)
        {
            // The library reports the problem with the INVALID_NODE_TYPE_ERR code.
            if (ex.Code == DOMException.INVALID_NODE_TYPE_ERR)
            {
                Console.WriteLine("Caught INVALID_NODE_TYPE_ERR:");
                Console.WriteLine($"Message : {ex.Message}");
            }
            else
            {
                // Re‑throw if it is a different DOMException
                throw;
            }
        }
    }

    // -------------------------------------------------------------------------
    // Stub that deliberately throws the exception – in real code this would be
    // an Aspose.SVG API call that triggers the error.
    // -------------------------------------------------------------------------
    static void PerformInvalidNodeOperation()
    {
        // The constructor (string name, string message) matches the documented overload.
        throw new DOMException("InvalidNode", "The supplied node is incorrect or has an incorrect ancestor for this operation.");
    }
}
