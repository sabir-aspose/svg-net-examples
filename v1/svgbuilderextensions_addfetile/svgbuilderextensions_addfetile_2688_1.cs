// Full‑parameter overload
builder.AddFeTile(in: "SourceGraphic", result: "tiled", x: 0, y: 0,
                 width: 40, height: 40, extend: tile => { /* extra config */ });

// Minimal overload – you configure everything inside the lambda
builder.AddFeTile(tile => { tile.In = "SourceGraphic"; tile.Width = 40; tile.Height = 40; });
