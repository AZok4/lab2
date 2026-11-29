
using System.Drawing;
using PaintApp.Shapes;

namespace PaintApp.Drawing
{
    public sealed class Drawing
    {
        private readonly List<Shape> _shapes = new();

        public IReadOnlyList<Shape> Shapes => _shapes;

        public void Add(Shape shape)
        {
            _shapes.Add(shape);
        }

        public void Remove(Shape shape)
        {
            _shapes.Remove(shape);
        }

        public void Clear()
        {
            _shapes.Clear();
        }

        public Shape? FindTopmost(Point point)
        {
            for (int i = _shapes.Count - 1; i >= 0; i--)
            {
                if (_shapes[i].Contains(point))
                    return _shapes[i];
            }

            return null;
        }

        public void DrawAll(Graphics graphics)
        {
            foreach (Shape shape in _shapes)
            {
                shape.Draw(graphics);
            }
        }
    }
}
