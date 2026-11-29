
using System.Drawing;

namespace PaintApp.Shapes
{
    public sealed class PencilShape : Shape
    {
        private readonly List<Point> _points = new();

        public IReadOnlyList<Point> Points => _points;

        public PencilShape(Point start, Color color, int width)
            : base(start, color, width)
        {
            _points.Add(start);
        }

        public override void MoveEnd(Point point)
        {
            base.MoveEnd(point);

            if (_points.Count == 0 || _points[^1] != point)
                _points.Add(point);
        }

        public override void MoveBy(int dx, int dy)
        {
            base.MoveBy(dx, dy);

            for (int i = 0; i < _points.Count; i++)
            {
                _points[i] = new Point(
                    _points[i].X + dx,
                    _points[i].Y + dy
                );
            }
        }

        public override void Draw(Graphics graphics)
        {
            using (Pen pen = CreatePen())
            {
                if (_points.Count == 1)
                {
                    graphics.DrawLine(
                        pen,
                        _points[0],
                        new Point(
                            _points[0].X + 1,
                            _points[0].Y + 1
                        )
                    );
                }
                else
                {
                    graphics.DrawLines(pen, _points.ToArray());
                }
            }
        }

        public override bool Contains(Point point)
        {
            if (_points.Count == 1)
            {
                return DistanceToSegment(
                    point, _points[0], _points[0]
                ) <= Math.Max(7, Width + 3);
            }

            for (int i = 1; i < _points.Count; i++)
            {
                if (DistanceToSegment(
                    point,
                    _points[i - 1],
                    _points[i]
                ) <= Math.Max(7, Width + 3))
                    return true;
            }

            return false;
        }
    }
}
