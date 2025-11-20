using System;
using Aspose.Svg.Dom;          // DOMException lives here

class Program
{
    static void Main()
    {
        // Simulate two SVG elements that could share an attribute
        var attrId = "myAttr";

        try
        {
            // First element adds the attribute – OK
            AddAttributeToElement("element1", attrId);

            // Second element tries to reuse the same attribute – error
            AddAttributeToElement("element2", attrId);
        }
        catch (DOMException ex) when (ex.Code == DOMException.INUSE_ATTRIBUTE_ERR)
        {
            Console.WriteLine($"Caught INUSE_ATTRIBUTE_ERR: {ex.Message}");
        }
    }

    // Very small helper that throws the specific DOMException
    static void AddAttributeToElement(string elementName, string attributeId)
    {
        // In a real scenario you would check the SVG DOM.
        // Here we just demonstrate the use of the constant.
        bool alreadyUsed = attributeId == "myAttr" && elementName != "element1";

        if (alreadyUsed)
        {
            // Throw the exception with the proper error code
            throw new DOMException("INUSE_ATTRIBUTE_ERR",
                                   $"Attribute '{attributeId}' is already in use on another element.");
        }

        Console.WriteLine($"{elementName}: attribute '{attributeId}' added.");
    }
}
