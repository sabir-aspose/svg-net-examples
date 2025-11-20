using Aspose.Svg;
using Aspose.Svg.Builder;

var builder = new SvgBuilder()
    .AddAnimate()
        .RequiredExtensions("http://example.com/myExtension")
        .From("0")
        .To("100")
        .Dur("5s")
    .End();

SvgDocument doc = builder.Build();
