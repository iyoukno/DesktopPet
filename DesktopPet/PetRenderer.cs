using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace DesktopPet;

public class PetRenderer
{
    private readonly Canvas _canvas;
    private readonly double _scale;

    // Body parts
    private readonly Ellipse _body, _head;
    private readonly Shape _earL, _earR, _earInnerL, _earInnerR;
    private readonly Ellipse _eyeL, _eyeR, _pupilL, _pupilR, _nose;
    private readonly Path _mouth, _tail, _armL, _armR;
    private readonly Ellipse _legL, _legR, _footL, _footR;
    private readonly Rectangle _cheekL, _cheekR;

    private const double W = 200, H = 200;

    public PetRenderer(Canvas canvas, double scale = 1.0)
    {
        _canvas = canvas;
        _scale = scale;

        canvas.Width = W * scale;
        canvas.Height = H * scale;

        var bodyColor = Color.FromRgb(255, 220, 180);
        var darkColor = Color.FromRgb(220, 170, 130);
        var pinkColor = Color.FromRgb(255, 180, 180);
        var whiteColor = Color.FromRgb(255, 250, 240);

        // Body
        _body = MakeEllipse(100, 130, 42, 38, bodyColor, 1.5, darkColor);
        _body.RenderTransformOrigin = new Point(0.5, 0.5);

        // Head
        _head = MakeEllipse(100, 72, 38, 35, bodyColor, 1.5, darkColor);
        _head.RenderTransformOrigin = new Point(0.5, 0.5);

        // Ears
        _earL = MakePolygon("60,45 45,15 78,35", bodyColor, 1, darkColor);
        _earR = MakePolygon("140,45 155,15 122,35", bodyColor, 1, darkColor);
        _earInnerL = MakePolygon("62,43 50,22 76,36", pinkColor, 0);
        _earInnerR = MakePolygon("138,43 150,22 124,36", pinkColor, 0);

        // Eyes
        _eyeL = MakeEllipse(83, 68, 8, 10, whiteColor, 1.2, darkColor);
        _eyeR = MakeEllipse(117, 68, 8, 10, whiteColor, 1.2, darkColor);
        _pupilL = MakeEllipse(84, 69, 5, 7, darkColor);
        _pupilR = MakeEllipse(116, 69, 5, 7, darkColor);

        // Cheeks
        _cheekL = new() { Width = 14 * scale, Height = 8 * scale, RadiusX = 7 * scale, RadiusY = 4 * scale, Fill = new SolidColorBrush(Color.FromArgb(80, 255, 150, 150)) };
        Canvas.SetLeft(_cheekL, 65 * scale); Canvas.SetTop(_cheekL, 78 * scale);
        _cheekR = new() { Width = 14 * scale, Height = 8 * scale, RadiusX = 7 * scale, RadiusY = 4 * scale, Fill = new SolidColorBrush(Color.FromArgb(80, 255, 150, 150)) };
        Canvas.SetLeft(_cheekR, 121 * scale); Canvas.SetTop(_cheekR, 78 * scale);

        // Nose
        _nose = MakeEllipse(100, 80, 4, 3, pinkColor);

        // Mouth
        _mouth = MakePath("M93,85 Q100,92 107,85", darkColor, 1.5);
        var mouth2 = MakePath("M96,87 Q100,90 104,87", darkColor, 1.2);

        // Whiskers
        var w1 = MakeLine(70, 80, 50, 75, darkColor, 1);
        var w2 = MakeLine(70, 83, 48, 83, darkColor, 1);
        var w3 = MakeLine(70, 86, 50, 91, darkColor, 1);
        var w4 = MakeLine(130, 80, 150, 75, darkColor, 1);
        var w5 = MakeLine(130, 83, 152, 83, darkColor, 1);
        var w6 = MakeLine(130, 86, 150, 91, darkColor, 1);

        // Arms
        _armL = MakePath("M55,115 Q35,125 40,145 Q42,150 48,148", bodyColor, 2, darkColor);
        _armL.RenderTransformOrigin = new Point(0.5, 0.8);
        _armR = MakePath("M145,115 Q165,125 160,145 Q158,150 152,148", bodyColor, 2, darkColor);
        _armR.RenderTransformOrigin = new Point(0.5, 0.8);

        // Legs
        _legL = MakeEllipse(82, 162, 14, 12, bodyColor, 1.2, darkColor);
        _legR = MakeEllipse(118, 162, 14, 12, bodyColor, 1.2, darkColor);
        _footL = MakeEllipse(82, 172, 12, 7, bodyColor, 1, darkColor);
        _footR = MakeEllipse(118, 172, 12, 7, bodyColor, 1, darkColor);

        // Tail
        _tail = MakePath("M140,145 Q175,140 180,110 Q185,85 170,75", bodyColor, 4, darkColor);
        _tail.RenderTransformOrigin = new Point(0, 0.5);
    }

    public void AddToCanvas()
    {
        _canvas.Children.Clear();
        // Layer order: tail, legs, body, arms, head, ears, face features
        _canvas.Children.Add(_tail);
        _canvas.Children.Add(_footL); _canvas.Children.Add(_footR);
        _canvas.Children.Add(_legL); _canvas.Children.Add(_legR);
        _canvas.Children.Add(_armL); _canvas.Children.Add(_armR);
        _canvas.Children.Add(_body);
        _canvas.Children.Add(_head);
        _canvas.Children.Add(_earL); _canvas.Children.Add(_earR);
        _canvas.Children.Add(_earInnerL); _canvas.Children.Add(_earInnerR);
        _canvas.Children.Add(_cheekL); _canvas.Children.Add(_cheekR);
        _canvas.Children.Add(_eyeL); _canvas.Children.Add(_eyeR);
        _canvas.Children.Add(_pupilL); _canvas.Children.Add(_pupilR);
        _canvas.Children.Add(_nose);
        _canvas.Children.Add(_mouth);
    }

    // --- Animation helpers ---

    public void SetBlink(double amount) // 0=open, 1=closed
    {
        var s = 1 - amount * 0.9;
        _eyeL.Height = 10 * s * _scale; _eyeR.Height = 10 * s * _scale;
        _pupilL.Height = 7 * s * _scale; _pupilR.Height = 7 * s * _scale;
    }

    public void SetBodySquash(double sy) // 1=normal, <1=compress, >1=stretch
    {
        _body.Height = 38 * sy * _scale;
    }

    public void SetBodyOffset(double dy)
    {
        Canvas.SetTop(_body, (130 + dy) * _scale);
    }

    public void SetArmAngle(double leftAngle, double rightAngle)
    {
        _armL.RenderTransform = new RotateTransform(leftAngle, 0, 0);
        _armR.RenderTransform = new RotateTransform(rightAngle, 0, 0);
    }

    public void SetTailWag(double angle)
    {
        _tail.RenderTransform = new RotateTransform(angle, 0, 0);
    }

    public void SetEyeHappy()
    {
        // Arc eyes for happy expression (^_^)
        _eyeL.Height = 6 * _scale;
        _eyeR.Height = 6 * _scale;
        _pupilL.Visibility = Visibility.Collapsed;
        _pupilR.Visibility = Visibility.Collapsed;
    }

    public void ResetEyes()
    {
        _eyeL.Height = 10 * _scale; _eyeR.Height = 10 * _scale;
        _pupilL.Visibility = Visibility.Visible;
        _pupilR.Visibility = Visibility.Visible;
    }

    // --- Helpers ---
    private Ellipse MakeEllipse(double cx, double cy, double rx, double ry, Color fill, double strokeThick = 0, Color? stroke = null)
    {
        var e = new Ellipse
        {
            Width = rx * 2 * _scale,
            Height = ry * 2 * _scale,
            Fill = new SolidColorBrush(fill),
            StrokeThickness = strokeThick * _scale,
        };
        if (stroke.HasValue) e.Stroke = new SolidColorBrush(stroke.Value);
        Canvas.SetLeft(e, (cx - rx) * _scale);
        Canvas.SetTop(e, (cy - ry) * _scale);
        return e;
    }

    private Path MakePath(string data, Color stroke, double thick, Color? fill = null)
    {
        var p = new Path
        {
            Data = Geometry.Parse(data),
            Stroke = new SolidColorBrush(stroke),
            StrokeThickness = thick * _scale,
            StrokeLineJoin = PenLineJoin.Round,
            StrokeStartLineCap = PenLineCap.Round,
            StrokeEndLineCap = PenLineCap.Round,
        };
        if (fill.HasValue) { p.Fill = new SolidColorBrush(fill.Value); p.StrokeThickness = thick * _scale; }
        return p;
    }

    private Polygon MakePolygon(string points, Color fill, double strokeThick, Color? stroke = null)
    {
        var pts = points.Split(' ').Select(p => p.Split(',')).Select(p => new Point(double.Parse(p[0]) * _scale, double.Parse(p[1]) * _scale)).ToArray();
        var poly = new Polygon
        {
            Fill = new SolidColorBrush(fill),
            Points = new PointCollection(pts),
            StrokeThickness = strokeThick * _scale,
        };
        if (stroke.HasValue) poly.Stroke = new SolidColorBrush(stroke.Value);
        return poly;
    }

    private Line MakeLine(double x1, double y1, double x2, double y2, Color stroke, double thick)
    {
        return new Line
        {
            X1 = x1 * _scale, Y1 = y1 * _scale, X2 = x2 * _scale, Y2 = y2 * _scale,
            Stroke = new SolidColorBrush(stroke),
            StrokeThickness = thick * _scale,
            StrokeStartLineCap = PenLineCap.Round,
            StrokeEndLineCap = PenLineCap.Round,
        };
    }
}
