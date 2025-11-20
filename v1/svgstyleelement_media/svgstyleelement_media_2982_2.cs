var doc = new SVGDocument();
doc.RootElement.AddStyle(s => s
    .Media("print")
    .Type("text/css")
    .Content(@"rect { fill: red; }"));
