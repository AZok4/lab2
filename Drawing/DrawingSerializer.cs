
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using PaintApp.Shapes;

namespace PaintApp.Drawing
{
    public static class DrawingSerializer
    {
        private sealed class DrawingData
        {
            public List<ShapeData> Shapes { get; set; } = new();
        }

        private sealed class ShapeData
        {
            public string Type { get; set; } = "";
            public int StartX { get; set; }
            public int StartY { get; set; }
            public int EndX { get; set; }
            public int EndY { get; set; }
            public int ColorArgb { get; set; }
            public int Width { get; set; }
            public List<PointData> Points { get; set; } = new();
        }

        private sealed class PointData
        {
            public int X { get; set; }
            public int Y { get; set; }
        }

        public static void Save(Drawing drawing, string filePath)
        {
            DrawingData data = new();

            foreach (Shape shape in drawing.Shapes)
            {
                ShapeData shapeData = new()
                {
                    Type = shape.GetType().Name,
                    StartX = shape.Start.X,
                    StartY = shape.Start.Y,
                    EndX = shape.End.X,
                    EndY = shape.End.Y,
                    ColorArgb = shape.Color.ToArgb(),
                    Width = shape.Width
                };

                if (shape is PencilShape pencil)
                {
                    shapeData.Points = pencil.Points
                        .Select(p => new PointData
                        {
                            X = p.X,
                            Y = p.Y
                        })
                        .ToList();
                }

                data.Shapes.Add(shapeData);
            }

            JsonSerializerOptions options = new()
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(filePath, json);
        }

        public static Drawing Load(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException(
                    "Файл рисунка не найден.", filePath);

            string json = File.ReadAllText(filePath);

            DrawingData data =
                JsonSerializer.Deserialize<DrawingData>(json)
                ?? throw new InvalidDataException(
                    "Не удалось прочитать файл рисунка.");

            Drawing drawing = new();

            foreach (ShapeData item in data.Shapes)
            {
                Point start = new(item.StartX, item.StartY);
                Point end = new(item.EndX, item.EndY);
                Color color = Color.FromArgb(item.ColorArgb);

                Shape shape = ShapeFactory.Create(
                    item.Type,
                    start,
                    color,
                    item.Width);

                if (shape is PencilShape)
                {
                    if (item.Points.Count > 1)
                    {
                        foreach (PointData point in item.Points.Skip(1))
                        {
                            shape.MoveEnd(new Point(point.X, point.Y));
                        }
                    }
                    else
                    {
                        shape.MoveEnd(end);
                    }
                }
                else
                {
                    shape.MoveEnd(end);
                }

                drawing.Add(shape);
            }

            return drawing;
        }
    }
}
