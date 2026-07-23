using System.Drawing;
using System.Diagnostics;
class Graph
{
    // ------ VARS / FIELDS ------
    // Static vars
    private static bool DEBUG_LOGGING = false;
    private static void LOG(object text)
    {
        if (DEBUG_LOGGING) Console.WriteLine(text);
    }
    public static class Default
    {
        public static readonly Color backgroundColor = Color.White;
        public static readonly Font font = new Font("Arial", 12);
        public static readonly Pen graphPen = new Pen(Color.FromArgb(30, 144, 255), 3);
        public static readonly Pen gridPen = new Pen(Color.LightGray, 1);
        public static readonly Pen axisPen = new Pen(Color.Black, 5);
        public static readonly Brush axisLabelBrush = Brushes.DodgerBlue;
    }
    // Nonstatic vars
    public readonly double[] rangeX;
    public readonly double[] rangeY;
    public readonly double originX;
    public readonly double originY;
    public readonly Color backgroundColor;
    public readonly Bitmap bitmap;
    public readonly Graphics graphics;
    public readonly bool axisOnPictureX;
    public readonly bool axisOnPictureY;
    public readonly int pxInUnitX;
    public readonly int pxInUnitY;
    public readonly int width;
    public readonly int height;
    public readonly double xMin;
    public readonly double xMax;
    public readonly double yMin;
    public readonly double yMax;
    // ------ CONSTRUCTOR ------
    public Graph(
        // Parameters
        double[] rangeX,
        double[] rangeY,
        int pxInUnitX,
        int pxInUnitY,
        Color? backgroundColor = null)
    {
        // Constructor body
        this.rangeX = rangeX;
        this.rangeY = rangeY;
        this.pxInUnitX = pxInUnitX;
        this.pxInUnitY = pxInUnitY;

        this.backgroundColor = backgroundColor ?? Default.backgroundColor;

        this.xMin = rangeX[0];
        this.xMax = rangeX[1];
        this.yMin = rangeY[0];
        this.yMax = rangeY[1];

        this.width = (int)((xMax - xMin) * pxInUnitX);
        this.height = (int)((yMax - yMin) * pxInUnitY);

        this.axisOnPictureX = xMin <= 0 && 0 <= xMax;
        this.axisOnPictureY = yMin <= 0 && 0 <= yMax;

        this.originX = -(int)(this.xMin * pxInUnitX);
        this.originY = (int)(this.yMax * pxInUnitY);

        this.bitmap = new Bitmap(this.width, this.height);
        this.graphics = Graphics.FromImage(bitmap);

        this.graphics.Clear(this.backgroundColor);

        Console.WriteLine("Graph instance created");
    }
    // ------ PRIVATE-INTENDED METHODS ------
    // Repeat for grid & axis
    public static void repeatWithSteps(double start, double stop, double step, int pxInUnit, Action<double> handleValue)
    {
        int minItemNumber = (int)(start / step);
        double startValue = minItemNumber * step;
        for (double v = startValue; v < stop; v += step)
        {
            handleValue(v);
        }
    }
    public static void repeatWithStepsCounted(double start, double stop, double step, int pxInUnit, Action<double, int> handleValue)
    {
        int minItemNumber = (int)(start / step);
        double startValue = minItemNumber * step;
        int itemNumber = minItemNumber;
        for (double v = startValue; v < stop; v += step)
        {
            handleValue(v, itemNumber);
            itemNumber++;
        }
    }
    // Map value to coordinate
    public double mapX(double xValue)
    {
        return this.originX + (xValue * this.pxInUnitX);
    }
    public double mapY(double yValue)
    {
        return this.originY - (yValue * this.pxInUnitY);
    }
    public PointF mapPoint(double xValue, double yValue)
    {
        return new PointF(
            (float)(mapX(xValue)),
            (float)(mapY(yValue))
        );
    }
    // Draw line, point
    public void drawPoint(Pen pen, PointF point)
    {
        if (pen.Width == 1)
        {
            this.bitmap.SetPixel((int)point.X, (int)point.Y, pen.Color);
            return;
        }
        this.graphics.FillEllipse(new SolidBrush(pen.Color), new RectangleF(point.X - pen.Width / 2, point.Y - pen.Width / 2, (int)pen.Width, (int)pen.Width));
    }
    public void drawLine(Pen pen, PointF point1, PointF point2)
    {
        this.graphics.DrawLine(pen, point1, point2);
    }
    // Resize bitmap
    public static Bitmap resizeBitmap(Bitmap largerBitmap, SizeF smallerSize)
    {
        double scale = Math.Min(((double)smallerSize.Width) / largerBitmap.Width, ((double)smallerSize.Height) / largerBitmap.Height);
        Size newSize = new Size((int)(largerBitmap.Width * scale), (int)(largerBitmap.Height * scale));
        Bitmap newBitmap = new Bitmap(largerBitmap, newSize);
        return newBitmap;
    }
    // Draw label image, string
    public void drawLabelImage(double value, int itemNumber, Func<double, int, Bitmap> makeLabelImage, SizeF? maxBoxSize, bool doesResizeBitmap, Func<PointF, Bitmap, PointF>? movePointByBitmap, PointF point)
    {
        Bitmap axisLabelBitmap = makeLabelImage(value, itemNumber);
        bool imageNeedsResize = (maxBoxSize?.Width < axisLabelBitmap.Width) || (maxBoxSize?.Height < axisLabelBitmap.Height);
        if (doesResizeBitmap && (maxBoxSize != null) && imageNeedsResize)
        {
            axisLabelBitmap = Graph.resizeBitmap(axisLabelBitmap, (SizeF)maxBoxSize);
        }

        PointF movedPoint = movePointByBitmap?.Invoke(point, axisLabelBitmap) ?? point;
        this.graphics.DrawImage(axisLabelBitmap, movedPoint);
        // this.graphics.DrawRectangle(Default.gridPen, movedPoint.X, movedPoint.Y, axisLabelBitmap.Width, axisLabelBitmap.Height); //added
    }
    public void drawLabelString(double value, int itemNumber, Func<double, int, string>? makeLabelString, string? unit, Func<PointF, string, Font, StringFormat?, PointF>? movePointByString, SizeF? maxBoxSize, PointF point, Font font, Brush brush, StringFormat? format)
    {
        makeLabelString = makeLabelString ?? ((value, itemNumber) => (Math.Round(value, 2).ToString() + unit));

        string label = makeLabelString(value, itemNumber);

        PointF movedPoint = movePointByString?.Invoke(point, label, font, format) ?? point;

        if (maxBoxSize == null)
        {
            this.graphics.DrawString(label, font, brush, movedPoint, format);
        }
        else
        {
            RectangleF rect = new RectangleF(movedPoint, (SizeF)maxBoxSize);
            this.graphics.DrawString(label, font, brush, rect, format);
        }
    }
    // Label axis customizable
    public void labelAxisCustom(
        double start,
        double stop,
        double step,
        int pxInUnit,

        Action<double, int>? handleValue = null,
        Func<double, int, Bitmap>? makeLabelImage = null,
        Func<PointF, Bitmap, PointF>? movePointByBitmap = null,
        Func<double, int, string>? makeLabelString = null,
        Func<double, (double, double)>? valueToCoords = null,
        Func<PointF, string, Font, StringFormat?, PointF>? movePointByString = null,

        Func<PointF, PointF>? movePoint = null,
        bool doesResizeBitmap = true,
        bool doesHideZero = true,
        string? unit = null,

        SizeF? maxBoxSize = null,
        Font? font = null,
        Brush? brush = null,
        StringFormat? format = null
        )
    {
        handleValue = handleValue ?? ((value, itemNumber) =>
        {
            if (doesHideZero && itemNumber == 0) { return; }

            valueToCoords = valueToCoords ?? throw new ArgumentException("With handleValue == null cannot parameter valueToCoords be null", nameof(valueToCoords));

            (double coordX, double coordY) = valueToCoords(value);
            PointF point = mapPoint(coordX, coordY);
            point = movePoint?.Invoke(point) ?? point;

            if (makeLabelImage != null) drawLabelImage(value, itemNumber, makeLabelImage, maxBoxSize, doesResizeBitmap, movePointByBitmap, point);

            if (makeLabelString != null || unit != null) drawLabelString(value, itemNumber, makeLabelString, unit, movePointByString, maxBoxSize, point, font ?? Default.font, brush ?? Default.axisLabelBrush, format);
        });

        repeatWithStepsCounted(start, stop, step, pxInUnit, handleValue);
    }
    // ------ PUBLIC METHODS ------
    // Draw grid on picture, label
    public void DrawGrid(string direction = "xy", double gridSizeX = 0.25, double? gridSizeY = null, Pen? pen = null)
    {
        gridSizeY = gridSizeY ?? gridSizeX;
        pen = pen ?? Default.gridPen;
        LOG("gridSizeX, Y: " + gridSizeX + " " + gridSizeY);
        
        if (direction.Contains("x"))
        {
            repeatWithSteps(this.xMin, this.xMax, gridSizeX, this.pxInUnitX, value =>
            {
                float currentX = (float)mapX(value);
                drawLine(pen, new PointF(currentX, 0), new PointF(currentX, this.height));
            });
        }
        if (direction.Contains("y"))
        {
            repeatWithSteps(this.yMin, this.yMax, (double)gridSizeY, this.pxInUnitY, handleValue: value =>
            {
                float currentY = (float)mapY(value);
                drawLine(pen, new PointF(0, currentY), new PointF(this.width, currentY));
            });
        }
    }
    public void DrawAxis(string direction = "xy", Pen? pen = null)
    {
        pen = pen ?? Default.axisPen;

        if (this.axisOnPictureX && direction.Contains("x"))
        {
            drawLine(pen, new PointF(0, (float)this.originY), new PointF(this.width - 1, (float)this.originY));
        }
        if (this.axisOnPictureY && direction.Contains("y"))
        {
            drawLine(pen, new PointF((float)originX, 0), new PointF((float)originX, this.height - 1));
        }
    }
    // Label axis overloaded
    public void LabelAxis(Action<double, int> handleValue, double step = 1)
    {
        labelAxisCustom(this.xMin, this.xMax, step, this.pxInUnitX, handleValue: handleValue);
    }
    public void LabelAxis(string unit = "", Func<PointF, PointF>? movePoint = null, string direction = "xy", double step = 1, SizeF? maxBoxSize = null, Font? font = null, Brush? brush = null, StringFormat? format = null, bool doesHideZero = true)
    {
        if (direction.Contains("x"))
        {
            labelAxisCustom(this.xMin, this.xMax, step, this.pxInUnitX, valueToCoords: v => (v, 0), unit: unit, movePoint: movePoint, maxBoxSize: maxBoxSize, font: font, brush: brush, format: format, doesHideZero: doesHideZero);
        }
        if (direction.Contains("y"))
        {
            labelAxisCustom(this.yMin, this.yMax, step, this.pxInUnitY, valueToCoords: v => (0, v), unit: unit, movePoint: movePoint, maxBoxSize: maxBoxSize, font: font, brush: brush, format: format, doesHideZero: doesHideZero);
        }
    }
    public void LabelAxis(string unit, Func<PointF, string, Font, StringFormat?, PointF> movePointByString, string direction = "xy", double step = 1, SizeF? maxBoxSize = null, Font? font = null, Brush? brush = null, StringFormat? format = null, bool doesHideZero = true)
    {
        if (direction.Contains("x"))
        {
            labelAxisCustom(this.xMin, this.xMax, step, this.pxInUnitX, valueToCoords: v => (v, 0), unit: unit, movePointByString: movePointByString, maxBoxSize: maxBoxSize, font: font, brush: brush, format: format, doesHideZero: doesHideZero);
        }
        if (direction.Contains("y"))
        {
            labelAxisCustom(this.yMin, this.yMax, step, this.pxInUnitY, valueToCoords: v => (0, v), unit: unit, movePointByString: movePointByString, maxBoxSize: maxBoxSize, font: font, brush: brush, format: format, doesHideZero: doesHideZero);
        }
    }
    public void LabelAxis(Func<double, int, string>? makeLabelString, Func<PointF, PointF>? movePoint = null, string direction = "xy", double step = 1, SizeF? maxBoxSize = null, Font? font = null, Brush? brush = null, StringFormat? format = null, bool doesHideZero = true)
    {
        if (direction.Contains("x"))
        {
            labelAxisCustom(this.xMin, this.xMax, step, this.pxInUnitX, valueToCoords: v => (v, 0), makeLabelString: makeLabelString, movePoint: movePoint, maxBoxSize: maxBoxSize, font: font, brush: brush, format: format, doesHideZero: doesHideZero);
        }
        if (direction.Contains("y"))
        {
            labelAxisCustom(this.yMin, this.yMax, step, this.pxInUnitY, valueToCoords: v => (0, v), makeLabelString: makeLabelString, movePoint: movePoint, maxBoxSize: maxBoxSize, font: font, brush: brush, format: format, doesHideZero: doesHideZero);
        }
    }
    public void LabelAxis(Func<double, int, string>? makeLabelString, Func<PointF, string, Font, StringFormat?, PointF> movePointByString, string direction = "xy", double step = 1, SizeF? maxBoxSize = null, Font? font = null, Brush? brush = null, StringFormat? format = null, bool doesHideZero = true)
    {
        if (direction.Contains("x"))
        {
            labelAxisCustom(this.xMin, this.xMax, step, this.pxInUnitX, valueToCoords: v => (v, 0), makeLabelString: makeLabelString, movePointByString: movePointByString, maxBoxSize: maxBoxSize, font: font, brush: brush, format: format, doesHideZero: doesHideZero);
        }
        if (direction.Contains("y"))
        {
            labelAxisCustom(this.yMin, this.yMax, step, this.pxInUnitY, valueToCoords: v => (0, v), makeLabelString: makeLabelString, movePointByString: movePointByString, maxBoxSize: maxBoxSize, font: font, brush: brush, format: format, doesHideZero: doesHideZero);
        }
    }
    public void LabelAxis(Func<double, int, Bitmap> makeLabelImage, Func<PointF, PointF>? movePoint = null, string direction = "xy", double step = 1, SizeF? maxBoxSize = null, Font? font = null, Brush? brush = null, StringFormat? format = null, bool doesHideZero = true)
    {
        if (direction.Contains("x"))
        {
            labelAxisCustom(this.xMin, this.xMax, step, this.pxInUnitX, valueToCoords: v => (v, 0), makeLabelImage: makeLabelImage, movePoint: movePoint, maxBoxSize: maxBoxSize, font: font, brush: brush, format: format, doesHideZero: doesHideZero);
        }
        if (direction.Contains("y"))
        {
            labelAxisCustom(this.yMin, this.yMax, step, this.pxInUnitY, valueToCoords: v => (0, v), makeLabelImage: makeLabelImage, movePoint: movePoint, maxBoxSize: maxBoxSize, font: font, brush: brush, format: format, doesHideZero: doesHideZero);
        }
    }
    public void LabelAxis(Func<double, int, Bitmap> makeLabelImage, Func<PointF, Bitmap, PointF> movePointByBitmap, string direction = "xy", double step = 1, SizeF? maxBoxSize = null, Font? font = null, Brush? brush = null, StringFormat? format = null, bool doesHideZero = true)
    {
        if (direction.Contains("x"))
        {
            labelAxisCustom(this.xMin, this.xMax, step, this.pxInUnitX, valueToCoords: v => (v, 0), makeLabelImage: makeLabelImage, movePointByBitmap: movePointByBitmap, maxBoxSize: maxBoxSize, font: font, brush: brush, format: format, doesHideZero: doesHideZero);
        }
        if (direction.Contains("y"))
        {
            labelAxisCustom(this.yMin, this.yMax, step, this.pxInUnitY, valueToCoords: v => (0, v), makeLabelImage: makeLabelImage, movePointByBitmap: movePointByBitmap, maxBoxSize: maxBoxSize, font: font, brush: brush, format: format, doesHideZero: doesHideZero);
        }
    }
    // Label zero
    public void LabelZero(string text = "0", Func<PointF, PointF>? movePoint = null, Func<PointF, string, Font, StringFormat?, PointF>? movePointByString = null, Font? font = null, Brush? brush = null, StringFormat? format = null)
    {
        font = font ?? Default.font;
        brush = brush ?? Default.axisLabelBrush;
        PointF point = mapPoint(0, 0);
        point = movePoint?.Invoke(point) ?? point;
        point = movePointByString?.Invoke(point, text, font, format) ?? point;
        this.graphics.DrawString(text, font, brush, (PointF)point, format);
    }
    // Custom plot, function plot
    public void CustomPlot(Func<double, (double, double)> func, double start, double stop, double step, Pen? pen = null, bool doesConnectPoints = true)
    {
        pen = pen ?? Default.graphPen;
        double currentX, currentY, nextX, nextY;
        PointF currentCoords, nextCoords;
        bool xVisibleCurrently, yVisibleCurrently, xVisibleNext, yVisibleNext;
        for (double i = start; i < stop; i += step)
        {
            try
            {
                (currentX, currentY) = func(i);
                (nextX, nextY) = func(i + step);

                xVisibleCurrently = this.xMin <= currentX && currentX <= this.xMax;
                yVisibleCurrently = this.yMin <= currentY && currentY <= this.yMax;

                xVisibleNext = this.xMin <= nextX && nextX <= this.xMax;
                yVisibleNext = this.yMin <= nextY && nextY <= this.yMax;

                if (!(xVisibleCurrently && yVisibleCurrently) && !(xVisibleNext && yVisibleNext)) continue;

                currentCoords = mapPoint(currentX, currentY);

                nextCoords = mapPoint(nextX, nextY);

                if (doesConnectPoints) drawLine(pen, currentCoords, nextCoords);
                else drawPoint(pen, currentCoords);
            }
            catch (Exception exc)
            {
                LOG("Exception - CustomPlot: ");
                LOG(exc);
            }
        }
    }
    public void FunctionPlot(Func<double, (double, double)> func, Pen? pen = null)
    {
        CustomPlot(func: func, start: this.xMin, stop: this.xMax, step: (1 / ((double)pxInUnitX)), pen);
    }
    // Save, show image
    public void SaveGraph(string fileName = "bitmap.bmp")
    {
        this.bitmap.Save(fileName);
        Console.Write("Image saved as ");
        Console.ForegroundColor = ConsoleColor.Blue; Console.WriteLine(fileName); Console.ResetColor();
    }
    public void ShowImage(string fileName = "bitmap.bmp")
    {
        Console.Write("Showing image ");
        Console.ForegroundColor = ConsoleColor.Blue; Console.WriteLine(fileName); Console.ResetColor();
        Process.Start("explorer", fileName);
    }
}