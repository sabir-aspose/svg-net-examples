Document doc = new Document();
DocumentType dt = doc.CreateDocumentType("svg", "-//W3C//DTD SVG 1.1//EN",
                                         "http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd",
                                         null);
doc.InsertBefore(dt, doc.DocumentElement);
