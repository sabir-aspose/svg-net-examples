using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // contains CharacterData and related DOM types

class Program
{
    static void Main()
    {
        // --------------------------------------------------------------
        // 1️⃣  Obtain a CharacterData node.
        //    In a real scenario you would load an SVG document and pick a
        //    text‑containing element (e.g. <text>, <title>, etc.).
        //    Here we use a helper method that pretends to return such a node.
        // --------------------------------------------------------------
        CharacterData charNode = GetSampleCharacterData();

        // --------------------------------------------------------------
        // 2️⃣  Use ToString() – it gives a ready‑made string that describes
        //     the node (type + current data).
        // --------------------------------------------------------------
        string nodeAsString = charNode.ToString();
        Console.WriteLine("CharacterData.ToString():");
        Console.WriteLine(nodeAsString);
        Console.WriteLine();

        // --------------------------------------------------------------
        // 3️⃣  The same information can be accessed via the dedicated
        //     properties if you need the raw values.
        // --------------------------------------------------------------
        Console.WriteLine("Data property   : " + charNode.Data);
        Console.WriteLine("Length property : " + charNode.Length);
        Console.WriteLine("First 5 chars   : " + charNode.SubstringData(0, 5));
    }

    // ------------------------------------------------------------------
    // Helper that creates a simple CharacterData instance for demo purposes.
    // In production you would get the node from an actual SVG DOM, e.g.:
    //   var doc = new SvgDocument("sample.svg");
    //   var textNode = (CharacterData)doc.GetElementById("myText");
    // ------------------------------------------------------------------
    static CharacterData GetSampleCharacterData()
    {
        // The concrete class that implements CharacterData for text nodes is
        // SvgTextElement (or similar).  Because the exact constructor signatures
        // are not listed in the provided documentation, we illustrate the idea
        // with a minimal mock implementation.
        var mock = new MockCharacterData("Hello, Aspose.SVG!");
        return mock;
    }
}

/* --------------------------------------------------------------
   Minimal mock that derives from CharacterData just to demonstrate
   the API.  Only the members that appear in the retrieved docs are
   used: Data, Length, SubstringData and the overridden ToString().
   -------------------------------------------------------------- */
class MockCharacterData : CharacterData
{
    private string _data;

    public MockCharacterData(string data) => _data = data;

    public override string Data
    {
        get => _data;
        set => _data = value;
    }

    public override int Length => _data.Length;

    public override string SubstringData(int offset, int count)
        => _data.Substring(offset, count);

    public override string ToString()
        => $"CharacterData (Length={Length}): \"{Data}\"";
}
