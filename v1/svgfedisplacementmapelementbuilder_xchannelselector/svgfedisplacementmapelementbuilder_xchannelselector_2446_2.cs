new SVGFEDisplacementMapElementBuilder()
    .XChannelSelector(ChannelSelector.R)   // ← selects the Red channel for X‑displacement
    .YChannelSelector(ChannelSelector.G)   // ← selects the Green channel for Y‑displacement
    .Scale(20)                              // displacement magnitude
    .In2("SourceGraphic");                  // second input image
