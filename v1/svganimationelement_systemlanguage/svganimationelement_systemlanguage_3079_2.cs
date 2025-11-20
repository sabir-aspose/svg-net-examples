using Aspose.Svg;
using Aspose.Svg.Builder;

var svg = new SvgBuilder()
            .Animate()
                .AttributeName("opacity")
                .From("0")
                .To("1")
                .Dur("2s")
                .SystemLanguage("en, fr")   // <-- sets systemLanguage attribute
                .RepeatCount("indefinite")
            .Build();

svg.Save("generated.svg");
