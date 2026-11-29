
using System.Drawing;

namespace PaintApp.Shapes
{
    public sealed class LineShape : Shape
    {
        public LineShape(Point start, Color color, int width)
            : base(start, color, width)
        {
        }

        public override void Draw(Graphics graphics)
        {
            using (Pen pen = CreatePen())
            {
                graphics.DrawLine(pen, Start, End);
            }
        }

        public override bool Contains(Point point)
        {
            return DistanceToSegment(point, Start, End)
                   <= Math.Max(6, Width + 3);
        }
    }
}
