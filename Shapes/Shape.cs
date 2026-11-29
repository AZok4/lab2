
using System.Drawing;
using System.Drawing.Drawing2D;

namespace PaintApp.Shapes
{
    public abstract class Shape
    {
        public Point Start { get; protected set; }
        public Point End { get; protected set; }

        public Color Color { get; }
        public int Width { get; }

        protected Shape(Point start, Color color, int width)
        {
            Start = start;
            End = start;

            Color = color;
            Width = Math.Max(1, width);
        }

        public virtual void MoveEnd(Point point)
        {
            End = point;
        }

        public virtual void MoveBy(int dx, int dy)
        {
            Start = new Point(Start.X + dx, Start.Y + dy);
            End = new Point(End.X + dx, End.Y + dy);
        }

        protected Rectangle Bounds()
        {
            return Rectangle.FromLTRB(
                Math.Min(Start.X, End.X),
                Math.Min(Start.Y, End.Y),
                Math.Max(Start.X, End.X),
                Math.Max(Start.Y, End.Y)
            );
        }

        public abstract void Draw(Graphics graphics);

        public abstract bool Contains(Point point);

        protected Pen CreatePen()
        {
            return new Pen(Color, Width)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };
        }

        protected static float DistanceToSegment(
            Point p, Point a, Point b)
        {
            float dx = b.X - a.X;
            float dy = b.Y - a.Y;

            if (dx == 0 && dy == 0)
            {
                return (float)Math.Sqrt(
                    Math.Pow(p.X - a.X, 2) +
                    Math.Pow(p.Y - a.Y, 2)
                );
            }

            float t = Math.Clamp(
                ((p.X - a.X) * dx + (p.Y - a.Y) * dy) /
                (dx * dx + dy * dy),
                0, 1
            );

            float x = a.X + t * dx;
            float y = a.Y + t * dy;

            return (float)Math.Sqrt(
                Math.Pow(p.X - x, 2) +
                Math.Pow(p.Y - y, 2)
            );
        }
    }
}
