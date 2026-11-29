
using System.Drawing;

namespace PaintApp.Shapes
{
    public sealed class RectShape : Shape
    {
        public RectShape(Point start, Color color, int width)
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

                graphics.DrawRectangle(pen, rectangle);
            }
        }

        public override bool Contains(Point point)
        {
            Rectangle rectangle = Bounds();

            rectangle.Inflate(
                Math.Max(6, Width + 2),
                Math.Max(6, Width + 2)
            );

            return rectangle.Contains(point);
        }
    }
}
