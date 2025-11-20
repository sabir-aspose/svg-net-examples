using System;
using Aspose.Svg.Drawing;          // Time lives in this namespace

class Program
{
    static void Main()
    {
        // Create two Time objects – use the appropriate constructor that fits your scenario.
        // (The exact constructor signature is not shown in the documentation, so replace the
        //  placeholders with real parameters, e.g. new Time(5, TimeUnit.Second).)
        Time t1 = new Time(/* value for t1 */);
        Time t2 = new Time(/* value for t2 */);

        // Use the > operator – internally this calls Time.op_GreaterThan.
        bool result = t1 > t2;

        Console.WriteLine($"{t1} > {t2}  =>  {result}");
    }
}
