new SVGFEConvolveMatrixElementBuilder()
    .Order(3)                     // sets order="3 3"
    .KernelMatrix(...values...)   // sets the kernelMatrix attribute
    .TargetX(1).TargetY(1)        // optional – sets targetX/targetY
    .Build();                     // creates the actual SVGFEConvolveMatrixElement
