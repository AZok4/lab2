
using System.Drawing;
using PaintApp.Shapes;

namespace PaintApp.Drawing
{
    public static class ShapeFactory
    {
        private static readonly Dictionary<
            string,
            Func<Point, Color, int, Shape>
        > Kinds = new(StringComparer.OrdinalIgnoreCase)
        {
            ["LineShape"] = (p, c, w) =>
                new LineShape(p, c, w),

            ["RectShape"] = (p, c, w) =>
                new RectShape(p, c, w),

            ["EllipseShape"] = (p, c, w) =>
                new EllipseShape(p, c, w),

            ["PencilShape"] = (p, c, w) =>
                new PencilShape(p, c, w)
        };

        public static IEnumerable<string> Names => Kinds.Keys;

        public static Shape Create(
            string kind,
            Point start,
            Color color,
            int width)
        {
            if (Kinds.TryGetValue(kind, out var creator))
            {
                return creator(start, color, width);
            }

            throw new InvalidDataException(
                $"Неизвестный тип фигуры: {kind}"
            );
        }
    }
}
