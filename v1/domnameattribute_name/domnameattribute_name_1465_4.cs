var attr = (DOMNameAttribute)Attribute.GetCustomAttribute(
               typeof(MyRectangle), typeof(DOMNameAttribute));
Console.WriteLine(attr.Name);   // → "rect"
