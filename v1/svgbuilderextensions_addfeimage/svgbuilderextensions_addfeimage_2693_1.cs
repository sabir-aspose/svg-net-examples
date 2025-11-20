AddFeImage(
    this TBuilder builder,
    string href,                                   // URL of the external image
    OneOf<double, (double, LengthType)> x,         // x‑position of the image
    OneOf<double, (double, LengthType)> y,         // y‑position of the image
    OneOf<double, (double, LengthType)> width,     // width of the image
    OneOf<double, (double, LengthType)> height,    // height of the image
    OneOf<Color, Paint, string> result,            // name of the result for later use
    OneOf<Color, Paint, string> preserveAspectRatio,
    string filterUnits,
    Action<SVGFEImageElementBuilder> configure)   // optional further configuration
