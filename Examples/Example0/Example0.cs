using System.Drawing;

Graph graph = new Graph(
    rangeX: new double[] { -1.5, 5},
    rangeY: new double[] { -1.25, 2 },
    pxInUnitX: 800,
    pxInUnitY: 800
);

graph.DrawGrid();
graph.DrawGrid(gridSizeX: 1, gridSizeY: 1, pen: new Pen(Color.DarkGray, 3));
graph.DrawAxis();

graph.FunctionPlot(x => (x, Math.Sin(x)), new Pen(Color.OrangeRed, 5));

graph.CustomPlot(
    func: alpha => (
        Math.Cos(alpha), 
        Math.Sin(alpha)
    ), 
    start: 0, 
    stop: 6.28, 
    step: 10e-4, 
    pen: new Pen(Color.FromArgb(128, 30, 144, 255), 8)
);


graph.SaveGraph();
graph.ShowImage();

