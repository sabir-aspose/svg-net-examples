using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Choose a display behaviour for an SVG element
        DisplayType chosenDisplay = DisplayType.InlineBlock;

        // Simple demonstration: write the selected value to console
        Console.WriteLine($"Selected display type: {chosenDisplay}");

        // Example of using the enum in a switch – you could map it to
        // builder calls or style strings in real code.
        string cssDisplay = chosenDisplay switch
        {
            DisplayType.Inline        => "inline",
            DisplayType.Block         => "block",
            DisplayType.ListItem      => "list-item",
            DisplayType.InlineBlock   => "inline-block",
            DisplayType.Table         => "table",
            DisplayType.InlineTable   => "inline-table",
            DisplayType.TableRowGroup => "table-row-group",
            DisplayType.TableHeaderGroup => "table-header-group",
            DisplayType.TableFooterGroup => "table-footer-group",
            DisplayType.TableRow      => "table-row",
            DisplayType.TableColumnGroup => "table-column-group",
            _ => "inline" // fallback
        };

        Console.WriteLine($"Corresponding CSS value: {cssDisplay}");
    }
}
