using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Create an empty CSS style sheet.
        var css = new CSSStyleSheet();

        // 2. Add a @keyframes rule named "fade".
        //    AppendRule expects the full rule text (key selector + declarations).
        var keyframes = (ICSSKeyframesRule)css.InsertRule("@keyframes fade {}", 0);
        Console.WriteLine($"Keyframes name: {keyframes.Name}");

        // 3. Append two key‑frame rules: from (0%) and to (100%).
        keyframes.AppendRule("from { opacity: 0; }");
        keyframes.AppendRule("to   { opacity: 1; }");

        // 4. Find a rule by its key and modify its style.
        var fromRule = keyframes.FindRule("0%");
        if (fromRule != null)
        {
            fromRule.Style.SetProperty("background-color", "red");
        }

        // 5. Delete the "to" rule (key = "1").
        keyframes.DeleteRule("1");

        // 6. Output the resulting CSS text.
        Console.WriteLine(css.CssText);
    }
}
