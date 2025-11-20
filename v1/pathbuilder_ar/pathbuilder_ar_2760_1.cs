PathBuilder Ar(
    double rx,          // x‑radius of the ellipse
    double ry,          // y‑radius of the ellipse
    double xAxisRotation, // rotation of the ellipse’s x‑axis (degrees)
    bool largeArcFlag, // true → take the larger arc, false → the smaller one
    bool sweepFlag,    // true → sweep clockwise, false → counter‑clockwise
    double dx,         // x‑offset of the end point (relative to current point)
    double dy)         // y‑offset of the end point (relative to current point)
