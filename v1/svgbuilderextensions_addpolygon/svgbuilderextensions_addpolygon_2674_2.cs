svgBuilder.AddPolygon(
    points: new double[] { 20,20, 180,20, 100,140 },
    fill: Color.Yellow,
    stroke: Color.Orange,
    extend: p => p.StrokeWidth(2));   // p is SVGPolygonElementBuilder
