
using System.Drawing;

namespace PaintApp.Shapes
{
    public sealed class EllipseShape : Shape
    {
        public EllipseShape(Point start, Color color, int width)
            : base(start, color, width)
        {
        }

        public override void Draw(Graphics graphics)
        {
            using (Pen pen = CreatePen())
            {
                Rectangle rectangle = Bounds();

                if (rectangle.Width == 0)
                    rectangle.Width = 1;

                if (rectangle.Height == 0)
                    rectangle.Height = 1;

                graphics.DrawEllipse(pen, rectangle);
            }
        }

        public override bool Contains(Point point)
        {
            Rectangle rectangle = Bounds();

            rectangle.Inflate(
                Math.Max(6, Width + 2),
                Math.Max(6, Width + 2)
            );

            if (rectangle.Width <= 0 ||
                rectangle.Height <= 0)
                return false;

            double nx =
                (point.X - rectangle.Left - rectangle.Width / 2.0)
                / (rectangle.Width / 2.0);

            double ny =
                (point.Y - rectangle.Top - rectangle.Height / 2.0)
                / (rectangle.Height / 2.0);

            return nx * nx + ny * ny <= 1.15;
        }
    }
}
