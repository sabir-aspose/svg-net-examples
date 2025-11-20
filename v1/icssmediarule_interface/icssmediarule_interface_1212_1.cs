using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Create an empty style sheet.
        var styleSheet = new CSSStyleSheet();

        // 2. Add a @media rule manually (the parser can also create it from text).
        //    InsertRule returns the index of the newly added rule.
        long mediaRuleIdx = styleSheet.InsertRule("@media screen { }", 0);

        // 3. Retrieve the media rule we just added.
        var mediaRule = (ICSSMediaRule)styleSheet.CSSRules[mediaRuleIdx];

        // 4. Insert a style rule inside the @media block.
        //    The rule will be placed at index 0 of the media block.
        mediaRule.InsertRule(".title { font-size:14px; }", 0);

        // 5. Enumerate the rules that belong to the media block.
        Console.WriteLine("Media types: " + string.Join(", ", mediaRule.Media));
        foreach (var innerRule in mediaRule.CSSRules)
        {
            Console.WriteLine("  Inside @media: " + innerRule.CSSText);
        }

        // 6. Remove the inner rule (optional).
        mediaRule.DeleteRule(0);
    }
}
