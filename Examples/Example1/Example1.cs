using System.Drawing;
// run command: dotnet run
// Create Graph instance
Graph graph = new Graph(
    rangeX: new double[] { -6.8976454, 6.5 },
    rangeY: new double[] { -2.5, 4.5123 },
    pxInUnitX: 1000,
    pxInUnitY: 1000
);
// Draw grid & axis
graph.DrawGrid(gridSizeX: Math.PI / 12, gridSizeY: 0.25);
graph.DrawGrid(gridSizeX: Math.PI, gridSizeY: 1, pen: new Pen(Color.DarkGray, 3));

graph.DrawGrid("x", gridSizeX: 1, pen: new Pen(Color.FromArgb(20, 255, 0, 0), 3));

graph.DrawAxis();


List<int> allHeights = new List<int>();
// start, stop, ... from label axis x
float maxBoxSizeWidth = (float)(Math.PI / 12 * graph.pxInUnitX);
float maxBoxSizeHeight = (float)-graph.yMin * graph.pxInUnitX;


Graph.repeatWithStepsCounted(
    start: graph.xMin,
    stop: graph.xMax,
    step: Math.PI / 12,
    pxInUnit: graph.pxInUnitX,
    (value, itemNumber) =>
    {
        int width, height;

        (width, height) = getFractionImageSize("π", "12", new Font("Calibri", 70));

        if (itemNumber != 1)
        {
            string itemNumberString = (itemNumber == -1) ? "-" : itemNumber.ToString();

            (width, height) = getAddedTimesImageSize(itemNumberString, width, height, new Font("Calibri", 70));
        }

        if (bitmapGetsResized(maxBoxSizeWidth, width, maxBoxSizeHeight, height))// if would get resized ...
        {
            (width, height) = getResizedImageSize(width, height, maxBoxSizeWidth, double.MaxValue);
        }

        allHeights.Add(height);
        return;

    }
);

SizeF boundingBoxSize = new SizeF(maxBoxSizeWidth, allHeights.Min());


// Console.WriteLine($"allHeights    {string.Join(", ", allHeights)}");
// Console.WriteLine($"allHeights.Min()    {allHeights.Min()}");
// Console.WriteLine($"boundingBoxSize    {boundingBoxSize}");


// axis x
// graph.labelAxisCustom(
//     start: graph.xMin,
//     stop: graph.xMax,
//     step: Math.PI / 12,
//     valueToCoords: v => (v, 0),
//     pxInUnit: graph.pxInUnitX,
//     makeLabelImage: (value, itemNumber) =>
//     {
//         string itemNumberString = itemNumber.ToString();
//         Bitmap bitmap1 = makeFractionImage("π", "12", new Font("Calibri", 70), Brushes.DarkOrange, Color.Black);
//         if (itemNumber == 1) { return bitmap1; }
//         itemNumberString = (itemNumber == -1) ? "-" : itemNumber.ToString();
//         Bitmap bitmap2 = addTimes(itemNumberString, bitmap1, new Font("Calibri", 70), Brushes.PaleVioletRed);
//         return bitmap2;
//     },
//     maxBoxSize: boundingBoxSize,
//     // maxBoxSize: new SizeF((float)(Math.PI / 12 * graph.pxInUnitX), (float)-graph.yMin * graph.pxInUnitX),
//     movePointByBitmap: (point, bitmap) =>
//     {
//         point.X -= bitmap.Width / 2;
//         // point.X -= 30;
//         return point;
//     }
// );
// // axis y
// graph.labelAxisCustom(
//     start: graph.yMin,
//     stop: graph.yMax,
//     step: 0.25,
//     pxInUnit: graph.pxInUnitY,
//     valueToCoords: v => (0, v),
//     makeLabelString: (value, itemNumber) => Math.Round(value, 2).ToString(),
//     movePointByString: (point, label, font, format) => { point.Y += 5; return point; }
// );

graph.LabelAxis(direction: "x");
graph.LabelAxis(direction: "y", step: 0.25);

graph.LabelAxis(
    direction: "x",
    step: Math.PI / 12,
    makeLabelImage: (value, itemNumber) =>
    {
        string itemNumberString = itemNumber.ToString();
        Bitmap bitmap1 = makeFractionImage("π", "12", new Font("Calibri", 20), Brushes.DarkOrange, Color.Black);
        // Bitmap bitmap1 = makeFractionImage("π", "12", new Font("Calibri", 70), Brushes.DarkOrange, Color.Black);
        if (itemNumber == 1) { return bitmap1; }
        itemNumberString = (itemNumber == -1) ? "-" : itemNumber.ToString();
        Bitmap bitmap2 = addTimes(itemNumberString, bitmap1, new Font("Calibri", 20), Brushes.PaleVioletRed);
        // Bitmap bitmap2 = addTimes(itemNumberString, bitmap1, new Font("Calibri", 70), Brushes.PaleVioletRed);
        return bitmap2;
    },
    maxBoxSize: boundingBoxSize,
    movePointByBitmap: (point, bitmap) =>
    {
        point.X -= bitmap.Width / 2;
        return point;
    }
);


graph.LabelZero(brush: Brushes.BlueViolet);

//
graph.FunctionPlot(x => (x, Math.Sin(x)), new Pen(Color.OrangeRed, 3));

graph.FunctionPlot(x => (x, Math.Pow(2, x)), new Pen(Color.DarkViolet, 3));

graph.FunctionPlot(x => (x, 1 / x), new Pen(Color.RebeccaPurple, 3));

graph.CustomPlot(
    func: alpha => (
        -2.5 + Math.Cos(9 * alpha) - Math.Pow(Math.Cos(200*alpha), 3),
         3   + Math.Sin(100*alpha) - Math.Pow(Math.Sin(9 * alpha), 4)
    ),
    start: 0,
    stop: 6.28,
    // step: 10e-4,
    step: 10e-5,
    pen: new Pen(Color.FromArgb(40, 30, 144, 255), 3)
);

graph.CustomPlot(
    func: alpha => (
        Math.Cos(alpha),
        Math.Sin(alpha)
    ),
    start: 0,
    stop: 6.28,
    step: 10e-2,
    doesConnectPoints: false,
    pen: new Pen(Color.Red, 15)
);

graph.CustomPlot(
    func: alpha => (
        Math.Cos(alpha),
        Math.Sin(alpha)
    ),
    start: 0,
    stop: 2*Math.PI,
    step: Math.PI / 3,
    pen: new Pen(Color.LimeGreen, 5)
);
//
// functions



Bitmap makeFractionImage(string nominator, string denominator, Font font, Brush brush, Color penColor, float? penWidth = null, StringFormat? format = null)
{
    Graphics measureGraphics = Graphics.FromImage(new Bitmap(1, 1));
    //
    SizeF nominatorSize = measureGraphics.MeasureString(nominator, font, PointF.Empty, format);
    SizeF denominatorSize = measureGraphics.MeasureString(denominator, font, PointF.Empty, format);
    //
    Pen pen = new Pen(penColor);
    penWidth = penWidth ?? 0.15f * font.Size;
    //
    pen.Width = (float)penWidth;
    //
    int width = (int)Math.Max(nominatorSize.Width, denominatorSize.Width);
    int height = (int)(pen.Width + nominatorSize.Height + denominatorSize.Height);
    //
    Bitmap bitmap = new Bitmap((int)width, (int)height);
    Graphics graphics = Graphics.FromImage(bitmap);
    //
    graphics.DrawString(nominator, font, brush, new PointF(0.5f * (width - nominatorSize.Width), 0));
    graphics.DrawLine(pen, new PointF(0, nominatorSize.Height), new PointF(width - 1, nominatorSize.Height));
    graphics.DrawString(denominator, font, brush, new PointF(0.5f * (width - denominatorSize.Width), nominatorSize.Height + pen.Width));
    //
    return bitmap;
}
(int, int) getFractionImageSize(string nominator, string denominator, Font font, float? penWidth = null, StringFormat? format = null)
{
    Graphics measureGraphics = Graphics.FromImage(new Bitmap(1, 1));
    //
    SizeF nominatorSize = measureGraphics.MeasureString(nominator, font, PointF.Empty, format);
    SizeF denominatorSize = measureGraphics.MeasureString(denominator, font, PointF.Empty, format);
    //
    penWidth = penWidth ?? 0.15f * font.Size;
    //
    int width = (int)Math.Max(nominatorSize.Width, denominatorSize.Width);
    int height = (int)(penWidth + nominatorSize.Height + denominatorSize.Height);

    return (width, height);
}



Bitmap addTimes(string text, Bitmap bitmap, Font font, Brush brush, StringFormat? format = null)
{
    Graphics measureGraphics = Graphics.FromImage(new Bitmap(1, 1));
    //
    SizeF textSize = measureGraphics.MeasureString(text, font, PointF.Empty, format);
    //
    int width = (int)(bitmap.Width + textSize.Width);
    int height = (int)Math.Max(bitmap.Height, textSize.Height);
    //
    Bitmap bitmap2 = new Bitmap((int)width, (int)height);
    Graphics graphics2 = Graphics.FromImage(bitmap2);
    //
    graphics2.DrawImage(bitmap, new PointF(width - bitmap.Width, 0.5f * (height - bitmap.Height)));
    graphics2.DrawString(text, font, brush, new PointF(0, 0.5f * (height - textSize.Height)));
    //
    return bitmap2;
}

(int, int) getAddedTimesImageSize(string text, int bitmapWidth, int bitmapHeight, Font font, StringFormat? format = null)
{

    Graphics measureGraphics = Graphics.FromImage(new Bitmap(1, 1));
    //
    SizeF textSize = measureGraphics.MeasureString(text, font, PointF.Empty, format);
    //
    int width = (int)(bitmapWidth + textSize.Width);
    int height = (int)Math.Max(bitmapHeight, textSize.Height);
    //
    return (width, height);
}


(int, int) getResizedImageSize(double largerBitmapWidth, double largerBitmapHeight, double smallerSizeWidth, double smallerSizeHeight)
{

    double scale = Math.Min(((double)smallerSizeWidth) / largerBitmapWidth, ((double)smallerSizeHeight) / largerBitmapHeight);
    (int width, int height) = ((int)(largerBitmapWidth * scale), (int)(largerBitmapHeight * scale));

    return (width, height);
}

bool bitmapGetsResized(float maxBoxSizeWidth, float axisLabelBitmapWidth, float maxBoxSizeHeight, float axisLabelBitmapHeight)
{
    return (maxBoxSizeWidth < axisLabelBitmapWidth) || (maxBoxSizeHeight < axisLabelBitmapHeight);
}


// Bitmap bitmap = makeFractionImage("46aab", "73", new Font("Arial", 120), Brushes.Black, new Pen(Color.Black));
// //
// Bitmap bitmap2 = addTimes("abcd", bitmap, new Font("Arial", 120), Brushes.Black);
// //
// bitmap2.Save("fraction.bmp");
// Console.WriteLine("fraction saved");


// Save & show
graph.SaveGraph();
graph.ShowImage();

